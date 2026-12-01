using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Menu: Tools > Radiopuzzel. Maakt het werkbriefje en de teksten voor de radio in de open scene.
/// </summary>
public static class RadioPuzzleMenu
{
    [MenuItem("Tools/Radiopuzzel/Maak werkbriefje")]
    public static void CreateWorkSlip()
    {
        // Papiertje (A6-formaat, 10,5 x 14,8 cm), oppakbaar in VR.
        Vector3 paperSize = new Vector3(0.105f, 0.002f, 0.148f);

        GameObject slip = new GameObject("Werkbriefje");
        PlaceInFrontOfSceneView(slip.transform);
        BoxCollider collider = slip.AddComponent<BoxCollider>();
        collider.size = paperSize;
        Rigidbody body = slip.AddComponent<Rigidbody>();
        body.mass = 0.02f;
        slip.AddComponent<XRGrabInteractable>();

        // Zichtbaar papier als kind, zonder eigen collider.
        GameObject paper = GameObject.CreatePrimitive(PrimitiveType.Cube);
        paper.name = "Papier";
        Object.DestroyImmediate(paper.GetComponent<BoxCollider>());
        paper.transform.SetParent(slip.transform, false);
        paper.transform.localScale = paperSize;

        // Tekst ligt plat op het papier, leesbaar van bovenaf.
        GameObject textObject = new GameObject("Tekst");
        textObject.transform.SetParent(slip.transform, false);
        textObject.transform.localPosition = new Vector3(0f, paperSize.y * 0.5f + 0.0005f, 0f);
        textObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        text.rectTransform.sizeDelta = new Vector2(0.09f, 0.13f);
        text.enableAutoSizing = true;
        text.fontSizeMin = 0.02f;
        text.fontSizeMax = 0.12f;
        text.color = new Color(0.12f, 0.12f, 0.18f);
        text.alignment = TextAlignmentOptions.TopLeft;
        text.text =
            "<b>WERKBON</b>  nr. 0412\n" +
            "<size=70%>Afdeling: onderhoud</size>\n\n" +
            "Radio werkplaats afstellen\n" +
            "op zender:\n\n" +
            "<size=160%><b>96,3 MHz</b></size>\n\n" +
            "<size=70%>Langzaam draaien,\nluister naar de ruis.\n— J.</size>";

        Undo.RegisterCreatedObjectUndo(slip, "Maak werkbriefje");
        Selection.activeGameObject = slip;
    }

    [MenuItem("Tools/Radiopuzzel/Maak display voor geselecteerde radio")]
    public static void CreateRadioTexts()
    {
        GameObject selected = Selection.activeGameObject;
        Radio radio = selected != null ? selected.GetComponentInParent<Radio>() : null;
        if (radio == null)
        {
            EditorUtility.DisplayDialog("Radiopuzzel", "Selecteer eerst een object met het Radio-script.", "OK");
            return;
        }

        Undo.RecordObject(radio, "Radio teksten");

        if (radio.frequencyDisplay == null)
        {
            TextMeshPro display = CreateText(radio.transform, "Frequentie display", new Vector3(0f, 0.1f, -0.1f), 0.5f);
            display.color = new Color(1f, 0.65f, 0.2f);
            display.text = radio.targetFrequency.ToString("0.0", new System.Globalization.CultureInfo("nl-NL")) + " MHz";
            radio.frequencyDisplay = display;
        }

        EditorUtility.SetDirty(radio);
    }

    private static TextMeshPro CreateText(Transform parent, string name, Vector3 worldOffset, float fontSize)
    {
        GameObject textObject = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(textObject, name);
        textObject.transform.SetParent(parent, true);
        textObject.transform.position = parent.position + worldOffset;
        textObject.transform.rotation = Quaternion.identity;

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        text.rectTransform.sizeDelta = new Vector2(0.4f, 0.1f);
        text.enableAutoSizing = true;
        text.fontSizeMin = 0.05f;
        text.fontSizeMax = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        return text;
    }

    private static void PlaceInFrontOfSceneView(Transform target)
    {
        SceneView view = SceneView.lastActiveSceneView;
        if (view != null)
            target.position = view.camera.transform.position + view.camera.transform.forward * 1f;
    }
}
