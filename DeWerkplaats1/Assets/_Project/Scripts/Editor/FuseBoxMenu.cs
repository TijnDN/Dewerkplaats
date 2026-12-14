using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Menu: Tools > Zekeringkast > Maak puzzel op geselecteerde kast.
/// Zet 4 zekeringplekken in de geselecteerde kast en legt 4 oppakbare zekeringen ervoor.
/// </summary>
public static class FuseBoxMenu
{
    private static readonly Color[] FuseColors =
    {
        new Color(0.9f, 0.15f, 0.15f), // 1 rood
        new Color(0.2f, 0.4f, 1f),     // 2 blauw
        new Color(1f, 0.85f, 0.1f),    // 3 geel
        new Color(0.7f, 0.25f, 0.9f),  // 4 paars
    };

    [MenuItem("Tools/Zekeringkast/Maak puzzel op geselecteerde kast")]
    public static void CreatePuzzle()
    {
        GameObject box = Selection.activeGameObject;
        if (box == null || EditorUtility.IsPersistent(box))
        {
            EditorUtility.DisplayDialog("Zekeringkast", "Selecteer eerst de zekeringkast (FuseBox) in de scene.", "OK");
            return;
        }

        if (box.GetComponentInChildren<FuseSocket>() != null &&
            !EditorUtility.DisplayDialog("Zekeringkast", "Deze kast heeft al zekeringplekken. Nog 4 extra maken?", "Ja", "Nee"))
            return;

        Undo.SetCurrentGroupName("Maak zekeringkast-puzzel");
        int group = Undo.GetCurrentGroup();

        if (box.GetComponent<FuseBoxPuzzle>() == null)
            Undo.AddComponent<FuseBoxPuzzle>(box);

        // Plekken in een rij, midden in de kast. Schuif ze daarna op de goede plek.
        Transform frame = box.transform.Find("FuseBoxFrame.001");
        Vector3 center = frame != null ? frame.localPosition : Vector3.zero;

        var holder = new GameObject("Zekering plekken");
        Undo.RegisterCreatedObjectUndo(holder, "Zekering plekken");
        holder.transform.SetParent(box.transform, false);
        holder.transform.localPosition = center;

        for (int i = 1; i <= 4; i++)
            CreateSocket(holder.transform, i, new Vector3(0f, 0f, (i - 2.5f) * 0.08f));

        CreateFuses(box.transform);

        Undo.CollapseUndoOperations(group);
        Selection.activeGameObject = holder;
        Debug.Log("Zekeringkast-puzzel gemaakt. Schuif 'Zekering plekken' naar de goede plek in de kast en verstop de 4 zekeringen in de ruimte.");
    }

    private static void CreateSocket(Transform parent, int number, Vector3 localPosition)
    {
        var go = new GameObject($"Plek {number}");
        Undo.RegisterCreatedObjectUndo(go, go.name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPosition;

        SphereCollider trigger = go.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = 0.04f;

        go.AddComponent<XRSocketInteractor>();

        FuseSocket socket = go.AddComponent<FuseSocket>();
        socket.requiredFuseNumber = number;
        socket.hintColor = FuseColors[number - 1];

        // Klein lampje boven de plek met de kleur van de zekering die hier hoort.
        GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        lamp.name = "Lampje";
        Object.DestroyImmediate(lamp.GetComponent<Collider>());
        lamp.transform.SetParent(go.transform, false);
        lamp.transform.localPosition = new Vector3(0f, 0.11f, 0f);
        lamp.transform.localScale = Vector3.one * 0.015f;
        socket.indicator = lamp.GetComponent<Renderer>();
    }

    private static void CreateFuses(Transform box)
    {
        string[] found = AssetDatabase.FindAssets("FuseBuis t:Prefab", new[] { "Assets/_Project/Prefabs/Environment" });
        GameObject prefab = found.Length > 0
            ? AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(found[0]))
            : null;

        for (int i = 1; i <= 4; i++)
        {
            GameObject fuse;
            if (prefab != null)
            {
                fuse = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            }
            else
            {
                fuse = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                fuse.transform.localScale = new Vector3(0.04f, 0.08f, 0.04f);
            }

            Undo.RegisterCreatedObjectUndo(fuse, "Zekering");
            fuse.name = $"Zekering {i}";
            fuse.transform.position = box.position + box.right * 0.35f + Vector3.up * 0.1f + box.forward * ((i - 2.5f) * 0.1f);
            fuse.transform.rotation = Quaternion.identity;

            if (fuse.GetComponentInChildren<Collider>() == null)
                fuse.AddComponent<BoxCollider>();

            Rigidbody body = fuse.GetComponent<Rigidbody>();
            if (body == null)
                body = fuse.AddComponent<Rigidbody>();
            body.mass = 0.1f;
            body.interpolation = RigidbodyInterpolation.Interpolate;

            if (fuse.GetComponent<XRGrabInteractable>() == null)
                fuse.AddComponent<XRGrabInteractable>();

            FusePlug plug = fuse.AddComponent<FusePlug>();
            plug.fuseNumber = i;
            plug.color = FuseColors[i - 1];
        }
    }
}
