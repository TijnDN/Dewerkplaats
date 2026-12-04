using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Puzzel 3: keypad op de archiefkast.
/// Zet dit script op de root van het keypad. Het zoekt zelf de toetsen op naam (Key01 t/m key012)
/// en maakt ze indrukbaar in VR (aanwijzen + trekker, of aanraken).
///
/// Indeling (zoals een telefoon):
///   Key01 Key02 Key03      1 2 3
///   Key04 key05 Key06  =   4 5 6
///   key07 key08 key09      7 8 9
///   key010 key011 key012   C 0 OK
/// </summary>
public class ArchiveKeypad : MonoBehaviour
{
    [Header("Code")]
    [Tooltip("De code die uit de werkbonnen volgt.")]
    public string correctCode = "3517";

    [Tooltip("Code meteen controleren zodra alle cijfers zijn ingetoetst (anders pas bij OK).")]
    public bool checkAutomatically = false;

    [Header("Display (optioneel)")]
    public TMP_Text display;

    [Header("Toetsen")]
    [Tooltip("Hoe ver een toets inzakt bij indrukken (meter).")]
    public float pressDepth = 0.004f;
    [Tooltip("Richting waarin de toets inzakt, in de ruimte van het keypad. Zakt hij de verkeerde kant op? Draai het teken om.")]
    public Vector3 pressDirection = new Vector3(-1f, 0f, 0f);
    [Tooltip("Minimale tijd tussen twee drukken op dezelfde toets.")]
    public float pressCooldown = 0.2f;

    [Header("Geluid")]
    [Range(0f, 1f)] public float volume = 0.5f;

    [Header("Na de goede code")]
    public ArchiveCabinet cabinet;
    public GameObject objectToActivate;
    public UnityEvent onUnlocked;
    public UnityEvent onWrongCode;

    public bool IsUnlocked { get; private set; }
    public string EnteredCode => entered;

    private enum KeyType { Digit, Clear, Enter }

    private class Key
    {
        public Transform transform;
        public Vector3 restPosition;
        public KeyType type;
        public int digit;
        public float lastPressTime = -10f;
        public Coroutine animation;
    }

    private readonly List<Key> keys = new List<Key>();
    private string entered = "";
    private bool showingResult;

    private AudioSource audioSource;
    private AudioClip beepClip;
    private AudioClip clearClip;
    private AudioClip okClip;
    private AudioClip wrongClip;

    private static readonly Regex KeyName = new Regex(@"^key0*(\d+)$", RegexOptions.IgnoreCase);

    private void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = 0.3f;
        audioSource.maxDistance = 8f;
        audioSource.rolloffMode = AudioRolloffMode.Linear;

        beepClip = CreateTone(1200f, 0.07f, false);
        clearClip = CreateTone(600f, 0.12f, false);
        okClip = CreateTwoTone(880f, 1320f, 0.15f);
        wrongClip = CreateTone(180f, 0.45f, true);

        FindKeys();
        UpdateDisplay();
    }

    private void FindKeys()
    {
        foreach (Transform child in GetComponentsInChildren<Transform>(true))
        {
            Match match = KeyName.Match(child.name.Trim());
            if (!match.Success)
                continue;

            int number = int.Parse(match.Groups[1].Value);
            var key = new Key { transform = child, restPosition = child.localPosition };

            if (number >= 1 && number <= 9) { key.type = KeyType.Digit; key.digit = number; }
            else if (number == 10) key.type = KeyType.Clear;
            else if (number == 11) { key.type = KeyType.Digit; key.digit = 0; }
            else if (number == 12) key.type = KeyType.Enter;
            else continue;

            MakePressable(key);
            keys.Add(key);
        }

        if (keys.Count == 0)
            Debug.LogWarning($"ArchiveKeypad '{name}': geen toetsen gevonden. De toetsen moeten Key01 t/m key012 heten.", this);
    }

    private void MakePressable(Key key)
    {
        if (key.transform.GetComponent<Collider>() == null)
            key.transform.gameObject.AddComponent<BoxCollider>();

        XRBaseInteractable interactable = key.transform.GetComponent<XRBaseInteractable>();
        if (interactable == null)
            interactable = key.transform.gameObject.AddComponent<XRSimpleInteractable>();

        interactable.selectEntered.AddListener(_ => Press(key));
    }

    private void Press(Key key)
    {
        if (Time.time - key.lastPressTime < pressCooldown)
            return;
        key.lastPressTime = Time.time;

        if (key.animation != null) StopCoroutine(key.animation);
        key.animation = StartCoroutine(AnimateKey(key));

        switch (key.type)
        {
            case KeyType.Digit: PressDigit(key.digit); break;
            case KeyType.Clear: Clear(); break;
            case KeyType.Enter: Submit(); break;
        }
    }

    // Publiek, zodat je ze ook vanuit UnityEvents kunt aanroepen.

    public void PressDigit(int digit)
    {
        if (IsUnlocked || showingResult)
            return;

        if (entered.Length >= correctCode.Length)
        {
            Play(clearClip);
            return;
        }

        entered += digit.ToString();
        Play(beepClip);
        UpdateDisplay();

        if (checkAutomatically && entered.Length == correctCode.Length)
            Submit();
    }

    public void Clear()
    {
        if (IsUnlocked || showingResult)
            return;

        entered = "";
        Play(clearClip);
        UpdateDisplay();
    }

    public void Submit()
    {
        if (IsUnlocked || showingResult)
            return;

        if (entered == correctCode)
            Unlock();
        else
            StartCoroutine(WrongCode());
    }

    private void Unlock()
    {
        IsUnlocked = true;
        Debug.Log("Archiefkast: goede code!");
        Play(okClip);
        SetDisplay("OPEN");

        if (cabinet != null) cabinet.Open();
        if (objectToActivate != null) objectToActivate.SetActive(true);
        onUnlocked?.Invoke();
        if (PuzzleManager.Instance != null) PuzzleManager.Instance.CompletePuzzle();
    }

    private IEnumerator WrongCode()
    {
        showingResult = true;
        Play(wrongClip);
        SetDisplay("FOUT");
        onWrongCode?.Invoke();

        yield return new WaitForSeconds(1.2f);

        entered = "";
        showingResult = false;
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        SetDisplay(entered.PadRight(correctCode.Length, '_'));
    }

    private void SetDisplay(string text)
    {
        if (display != null)
            display.text = text;
    }

    private IEnumerator AnimateKey(Key key)
    {
        Vector3 pressed = key.restPosition + pressDirection.normalized * pressDepth;
        const float half = 0.06f;

        for (float t = 0f; t < half; t += Time.deltaTime)
        {
            key.transform.localPosition = Vector3.Lerp(key.restPosition, pressed, t / half);
            yield return null;
        }
        for (float t = 0f; t < half; t += Time.deltaTime)
        {
            key.transform.localPosition = Vector3.Lerp(pressed, key.restPosition, t / half);
            yield return null;
        }
        key.transform.localPosition = key.restPosition;
        key.animation = null;
    }

    private void Play(AudioClip clip)
    {
        audioSource.PlayOneShot(clip, volume);
    }

    private static AudioClip CreateTone(float frequency, float seconds, bool square)
    {
        const int sampleRate = 44100;
        int length = Mathf.CeilToInt(sampleRate * seconds);
        float[] samples = new float[length];
        for (int i = 0; i < length; i++)
        {
            float wave = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate);
            if (square) wave = Mathf.Sign(wave) * 0.6f;
            float envelope = Mathf.Min(1f, i / 200f) * Mathf.Min(1f, (length - i) / 400f);
            samples[i] = wave * envelope * 0.5f;
        }
        AudioClip clip = AudioClip.Create("Keypad toon", length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateTwoTone(float first, float second, float secondsEach)
    {
        AudioClip a = CreateTone(first, secondsEach, false);
        AudioClip b = CreateTone(second, secondsEach * 1.5f, false);
        float[] da = new float[a.samples];
        float[] db = new float[b.samples];
        a.GetData(da, 0);
        b.GetData(db, 0);

        float[] all = new float[da.Length + db.Length];
        da.CopyTo(all, 0);
        db.CopyTo(all, da.Length);

        AudioClip clip = AudioClip.Create("Keypad goed", all.Length, 1, 44100, false);
        clip.SetData(all, 0);
        return clip;
    }
}
