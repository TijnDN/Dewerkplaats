using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    [Header("Props and items")]
    public Transform propsParent;
    public List<SpawnData> spawnList = new List<SpawnData>();

    [Header("Fuse Puzzle")]
    public Transform fusePuzzle;
    public Vector3[] fuseLocations;  // 0 = Fuse1    1 = fuse2  etc
    public Quaternion[] fuseRotations;  // 0 = Fuse1    1 = fuse2  etc
    public GameObject[] FusePrefab;  // 0 = Fuse1    1 = fuse2  etc
    public Vector3 fuseBoxLocation;
    public Quaternion fuseBoxRotation;
    public GameObject fuseBoxprefab;

    [Header("Radio Puzzle")]
    public Transform radioPuzzle;
    public Vector3 radioLocation;
    public Quaternion radioRotation;
    public GameObject radioPrefab;

    [Header("Keypad Puzzle")]
    public Transform keypadPuzzle;
    public Vector3 keypadLocation;
    public Quaternion keypadRotation;
    public GameObject keypadPrefab;

    [Header("Hint System")]
    private int i;
    public bool hint;
    public string[] hints; // 0 = hint 1, etc....
    public float interval = 90;
    public float curCooldown = 90;
    
    [Header("Extra Necessary Variables")]
    public Timer timer;


    private void FixedUpdate()
    {
        if(!timer.failed && hint)
        {
            curCooldown -= Time.deltaTime;
            if(curCooldown <= 0)
            {
                curCooldown = interval;
                RevealHint();
            }
        }
    }

    void RevealHint()
    {
        if (hints.Length == i)
        {
            return;
        }
        else
        {
            // hints[i];
            // what has to be done to reveal a hint
            i++;
        }
    }

    void StartGame()
    {
        ResetPuzzles();          // reset all puzzles

        ResetEnviremont();       // reset all envirementol settings/changes/interactables/lights

        timer.StartTimer();            // Start Timer so the player can start
    }

    public void FailGame()
    {
        
    }

    [ContextMenu("Reset Puzzles")]
    void ResetPuzzles()
    {
    // fuse puzzle
    // destroy puzzle
        foreach (Transform child in fusePuzzle)
        {
            Destroy(child.gameObject);
        }
        // Respawn fuses
        for (int i = 0; i < fuseLocations.Length; i++)
        {
            GameObject fuse = Instantiate(
                FusePrefab[i],
                fusePuzzle
            );
            fuse.transform.localPosition = fuseLocations[i];
            fuse.transform.localRotation = fuseRotations[i];
        }
        GameObject fuseBox = Instantiate(
            fuseBoxprefab,
            fusePuzzle
        );
        fuseBox.transform.localPosition = fuseBoxLocation;
        fuseBox.transform.localRotation = fuseBoxRotation;
          
        // Radio Puzzle
        // destroy puzzle
        foreach (Transform child in radioPuzzle)
        {
            Destroy(child.gameObject);
        }
        // Respawn Radio
        GameObject radio = Instantiate(
            radioPrefab,
            radioPuzzle
        );
        radio.transform.localPosition = radioLocation;
        radio.transform.localRotation = radioRotation;

        // keypad puzzle
        // destroy puzzle
        foreach (Transform child in keypadPuzzle)
        {
            Destroy(child.gameObject);
        }
        // Respawn keypad
        GameObject keypad = Instantiate(
            keypadPrefab,
            keypadPuzzle
        );
        keypad.transform.localPosition = keypadLocation;
        keypad.transform.localRotation = keypadRotation;
    }

    [ContextMenu("Reset Props")]
    void ResetEnviremont()
    {
        foreach (Transform child in propsParent)
        {
            Destroy(child.gameObject);
        }
        foreach (SpawnData spawn in spawnList)
        {
            Instantiate(
                spawn.prefab,
                spawn.spawnPosition,
                Quaternion.identity,
                propsParent
            );
        }
        // this part is for all the objects and interactables so think of the barrels or things like balls



        // light settings will have been reverted to the basic settings.



        // other changes needed
    }
}
