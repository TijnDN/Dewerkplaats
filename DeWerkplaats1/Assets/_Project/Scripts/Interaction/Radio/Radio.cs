using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Puzzel 2: de radio afstellen.
/// - De radio geeft altijd ruis (3D-geluid, zodat de speler hem kan vinden).
/// - Hoe dichter de knoppen bij de juiste stand, hoe zachter de ruis en hoe lager de fluittoon.
/// - Staan alle knoppen een moment goed, dan speelt de boodschap.
/// </summary>
public class Radio : MonoBehaviour
{
    [Header("Knoppen")]
    public RadioKnob[] knobs;

    [Tooltip("Seconden dat alle knoppen goed moeten staan voordat de boodschap start.")]
    public float holdTime = 1f;

    [Header("Frequentie-display (optioneel)")]
    [Tooltip("Frequentie die op het werkbriefje staat.")]
    public float targetFrequency = 96.3f;
    public TMP_Text frequencyDisplay;

    [Header("Ruis")]
    [Tooltip("Leeg laten = er wordt automatisch ruis gemaakt.")]
    public AudioClip noiseClip;
    [Range(0f, 1f)] public float noiseVolume = 0.6f;
    [Range(0f, 1f)] public float noiseVolumeOnStation = 0.05f;
    [Tooltip("Hoe ver je de radio nog hoort (meter).")]
    public float hearingDistance = 12f;

    [Header("Fluittoon bij het afstemmen")]
    [Range(0f, 1f)] public float whistleVolume = 0.2f;
    [Tooltip("Toonhoogte ver weg en vlak bij de juiste frequentie.")]
    public float whistlePitchFar = 2.5f;
    public float whistlePitchNear = 0.35f;

    [Header("Boodschap")]
    [Tooltip("Ingesproken boodschap die speelt als de frequentie klopt.")]
    public AudioClip messageClip;
    [Range(0f, 1f)] public float messageVolume = 1f;

    [Header("Na het oplossen")]
    public GameObject objectToActivate;
    public UnityEvent onSolved;

    public bool IsSolved { get; private set; }

    private AudioSource noiseSource;
    private AudioSource whistleSource;
    private AudioSource messageSource;

    private float smoothedProximity;
    private float holdTimer;
    private bool onStation;
    private Coroutine messageRoutine;

    private static readonly CultureInfo Dutch = new CultureInfo("nl-NL");

    private void Start()
    {
        // Geen knoppen ingesteld? Pak dan de knoppen die onder de radio hangen.
        if (knobs == null || knobs.Length == 0)
            knobs = GetComponentsInChildren<RadioKnob>();

        noiseSource = CreateSource("Ruis", noiseClip != null ? noiseClip : CreateNoiseClip(), true);
        whistleSource = CreateSource("Fluittoon", CreateToneClip(880f), true);
        messageSource = CreateSource("Boodschap", null, false);

        whistleSource.volume = 0f;
        noiseSource.volume = noiseVolume;
        noiseSource.Play();
        whistleSource.Play();
    }

    private void Update()
    {
        bool allCorrect = AllKnobsCorrect();

        holdTimer = allCorrect ? holdTimer + Time.deltaTime : 0f;

        if (!onStation && allCorrect && holdTimer >= holdTime)
            TuneIn();
        else if (onStation && !allCorrect)
            TuneOut();

        smoothedProximity = Mathf.MoveTowards(smoothedProximity, AverageProximity(), Time.deltaTime * 2f);
        UpdateAudio();
        UpdateDisplay();
    }

    private bool AllKnobsCorrect()
    {
        if (knobs == null || knobs.Length == 0)
            return false;

        foreach (RadioKnob knob in knobs)
        {
            if (knob == null || !knob.IsCorrect())
                return false;
        }
        return true;
    }

    private float AverageProximity()
    {
        if (knobs == null || knobs.Length == 0)
            return 0f;

        float total = 0f;
        int count = 0;
        foreach (RadioKnob knob in knobs)
        {
            if (knob == null) continue;
            total += knob.GetProximity();
            count++;
        }
        return count > 0 ? total / count : 0f;
    }

    private void UpdateAudio()
    {
        // Lichte flutter zodat de ruis levendig klinkt.
        float flutter = 0.85f + 0.3f * Mathf.PerlinNoise(Time.time * 6f, 0f);

        if (onStation)
        {
            noiseSource.volume = Mathf.MoveTowards(noiseSource.volume, noiseVolumeOnStation, Time.deltaTime);
            whistleSource.volume = Mathf.MoveTowards(whistleSource.volume, 0f, Time.deltaTime * 2f);
            return;
        }

        float p = smoothedProximity;

        // Ruis wordt zachter en iets doffer naarmate je dichterbij komt.
        noiseSource.volume = Mathf.Lerp(noiseVolume, noiseVolumeOnStation * 3f, p * p) * flutter;
        noiseSource.pitch = Mathf.Lerp(1f, 0.85f, p);

        // Fluittoon: pas hoorbaar in de buurt, zakt in toonhoogte als je dichterbij komt.
        float whistleAmount = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.9f, p));
        whistleSource.volume = whistleVolume * whistleAmount;
        whistleSource.pitch = Mathf.Lerp(whistlePitchFar, whistlePitchNear, p);
    }

    private void UpdateDisplay()
    {
        if (frequencyDisplay == null || knobs == null)
            return;

        float frequency = targetFrequency;
        foreach (RadioKnob knob in knobs)
        {
            if (knob != null)
                frequency += knob.FrequencyOffset();
        }
        frequencyDisplay.text = frequency.ToString("0.0", Dutch) + " MHz";
    }

    private void TuneIn()
    {
        onStation = true;
        Debug.Log("Correct radio frequency!");

        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(PlayMessage());

        if (!IsSolved)
        {
            IsSolved = true;
            if (objectToActivate != null)
                objectToActivate.SetActive(true);
            onSolved?.Invoke();
            if (PuzzleManager.Instance != null)
                PuzzleManager.Instance.CompletePuzzle();
        }
    }

    private void TuneOut()
    {
        onStation = false;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = null;
        messageSource.Stop();
    }

    private IEnumerator PlayMessage()
    {
        // Korte stilte zodat de ruis eerst wegzakt.
        yield return new WaitForSeconds(0.4f);

        if (messageClip != null)
        {
            messageSource.clip = messageClip;
            messageSource.volume = messageVolume;
            messageSource.Play();
        }

        messageRoutine = null;
    }

    private AudioSource CreateSource(string name, AudioClip clip, bool loop)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = loop;
        source.playOnAwake = false;
        source.spatialBlend = 1f; // 3D: de speler kan de radio op het gehoor vinden
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 0.5f;
        source.maxDistance = hearingDistance;
        source.dopplerLevel = 0f;
        return source;
    }

    private static AudioClip CreateNoiseClip()
    {
        const int sampleRate = 44100;
        int length = sampleRate * 2;
        float[] samples = new float[length];
        var random = new System.Random(1234);

        float low = 0f;
        for (int i = 0; i < length; i++)
        {
            float white = (float)(random.NextDouble() * 2.0 - 1.0);
            low = Mathf.Lerp(low, white, 0.15f); // beetje dof, klinkt meer als oude radio
            float crackle = random.NextDouble() < 0.0008 ? (float)(random.NextDouble() * 2.0 - 1.0) : 0f;
            samples[i] = (white * 0.35f + low * 0.65f + crackle) * 0.8f;
        }

        AudioClip clip = AudioClip.Create("Radio ruis", length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static AudioClip CreateToneClip(float frequency)
    {
        const int sampleRate = 44100;
        float[] samples = new float[sampleRate]; // 1 seconde = hele aantal trillingen, loopt naadloos
        for (int i = 0; i < samples.Length; i++)
            samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * i / sampleRate) * 0.5f;

        AudioClip clip = AudioClip.Create("Radio fluittoon", samples.Length, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
