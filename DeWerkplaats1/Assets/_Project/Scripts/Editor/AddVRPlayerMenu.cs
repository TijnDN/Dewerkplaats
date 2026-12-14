using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Menu: Tools > VR > Voeg VR-speler toe aan scene.
/// Zet de VR-speler (XR Origin (VR) Variant) in de open scene, met Input Action Manager en
/// XR Interaction Manager, en zet de oude gewone camera uit.
/// </summary>
public static class AddVRPlayerMenu
{
    private const string RigPath = "Assets/tijn Scripts/XR Origin (VR) Variant.prefab";
    private const string InputActionsGuid = "c348712bda248c246b8c49b3db54643f"; // XRI Default Input Actions

    [MenuItem("Tools/VR/Voeg VR-speler toe aan scene")]
    public static void AddVRPlayer()
    {
        GameObject rigPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(RigPath);
        if (rigPrefab == null)
        {
            EditorUtility.DisplayDialog("VR-speler", $"Kan de VR-speler niet vinden op:\n{RigPath}", "OK");
            return;
        }

        if (Object.FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>() != null &&
            !EditorUtility.DisplayDialog("VR-speler", "Deze scene heeft al een XR Origin. Toch nog een toevoegen?", "Ja", "Nee"))
            return;

        Undo.SetCurrentGroupName("Voeg VR-speler toe");
        int group = Undo.GetCurrentGroup();

        // Oude gewone camera(s) uitzetten en hun plek overnemen.
        Vector3 position = Vector3.zero;
        float yaw = 0f;
        foreach (Camera cam in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (cam.GetComponentInParent<Unity.XR.CoreUtils.XROrigin>() != null)
                continue;

            position = cam.transform.position - Vector3.up * 1.6f; // ongeveer ooghoogte eraf
            yaw = cam.transform.eulerAngles.y;
            Undo.RecordObject(cam.gameObject, "Camera uit");
            cam.gameObject.SetActive(false);
            Debug.Log($"VR-speler: gewone camera '{cam.name}' uitgezet.", cam);
        }

        // VR-speler.
        var rig = (GameObject)PrefabUtility.InstantiatePrefab(rigPrefab);
        Undo.RegisterCreatedObjectUndo(rig, "VR-speler");
        rig.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));

        foreach (XRRayInteractor ray in rig.GetComponentsInChildren<XRRayInteractor>(true))
        {
            Undo.RecordObject(ray, "UI aan");
            ray.enableUIInteraction = true; // knoppen in menu's aanwijzen
        }

        // XR Interaction Manager.
        if (Object.FindFirstObjectByType<XRInteractionManager>() == null)
        {
            var manager = new GameObject("XR Interaction Manager", typeof(XRInteractionManager));
            Undo.RegisterCreatedObjectUndo(manager, "XR Interaction Manager");
        }

        // Input Action Manager met de XRI-acties (anders doen de controllers niets).
        InputActionManager actionManager = Object.FindFirstObjectByType<InputActionManager>();
        if (actionManager == null)
        {
            var go = new GameObject("Input Action Manager");
            Undo.RegisterCreatedObjectUndo(go, "Input Action Manager");
            actionManager = go.AddComponent<InputActionManager>();
        }

        var actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetDatabase.GUIDToAssetPath(InputActionsGuid));
        if (actions != null && !actionManager.actionAssets.Contains(actions))
        {
            Undo.RecordObject(actionManager, "Acties");
            actionManager.actionAssets.Add(actions);
        }

        // World-space menu's laten werken met de VR-camera.
        Camera rigCamera = rig.GetComponentInChildren<Camera>(true);
        foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None))
        {
            if (canvas.renderMode != RenderMode.WorldSpace)
                continue;
            Undo.RecordObject(canvas, "Canvas camera");
            canvas.worldCamera = rigCamera;
        }

        Undo.CollapseUndoOperations(group);
        EditorSceneManager.MarkSceneDirty(rig.scene);
        Selection.activeGameObject = rig;
        Debug.Log("VR-speler toegevoegd. Controleer de plek en sla de scene op.");
    }
}
