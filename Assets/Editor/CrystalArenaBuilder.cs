#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class CrystalArenaBuilder
{
    [MenuItem("Tools/Crystal Arena/Build Demo Scene")]
    public static void Build()
    {
        const string sceneFolder = "Assets/Scenes";
        if (!Directory.Exists(sceneFolder)) Directory.CreateDirectory(sceneFolder);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.68f);
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Arena Ground";
        ground.transform.position = new Vector3(0, -0.5f, 0);
        ground.transform.localScale = new Vector3(18, 1, 18);
        ground.GetComponent<Renderer>().sharedMaterial = Material(new Color(0.12f, 0.16f, 0.22f));

        GameObject player = new GameObject("Crystal Explorer");
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f; cc.radius = 0.35f; cc.center = new Vector3(0, 0.9f, 0);
        player.AddComponent<CrystalPlayerController>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera cam = cameraObject.AddComponent<Camera>();
        cam.fieldOfView = 60;
        cameraObject.AddComponent<AudioListener>();
        SimpleFollowCamera follow = cameraObject.AddComponent<SimpleFollowCamera>();
        follow.SetTarget(player.transform);
        cameraObject.transform.position = new Vector3(0, 5, -7);

        Light sun = new GameObject("Directional Light").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.25f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        GameObject manager = new GameObject("Game Manager");
        manager.AddComponent<CrystalGameManager>();

        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 2f / 8f;
            Vector3 pos = new Vector3(Mathf.Cos(angle) * 5f, 1.2f, Mathf.Sin(angle) * 5f);
            GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Octahedron);
            crystal.name = "Crystal " + (i + 1);
            crystal.transform.position = pos;
            crystal.transform.localScale = Vector3.one * 0.75f;
            crystal.GetComponent<Renderer>().sharedMaterial = Material(new Color(0.1f, 0.85f, 1f));
            Collider col = crystal.GetComponent<Collider>();
            col.isTrigger = true;
            crystal.AddComponent<CrystalCollectible>();
            Rigidbody rb = crystal.AddComponent<Rigidbody>();
            rb.isKinematic = true; rb.useGravity = false;
        }

        GameObject canvasObject = new GameObject("HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();
        GameObject textObject = new GameObject("ScoreText");
        textObject.transform.SetParent(canvasObject.transform, false);
        Text label = textObject.AddComponent<Text>();
        label.text = "Crystals: 0"; label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 26; label.color = Color.white; label.alignment = TextAnchor.UpperLeft;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = new Vector2(0, 1); rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1); rect.anchoredPosition = new Vector2(24, -24);
        rect.sizeDelta = new Vector2(260, 50);

        EditorSceneManager.SaveScene(scene, sceneFolder + "/CrystalArena.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("Crystal Arena created. Open Assets/Scenes/CrystalArena.unity and press Play.");
    }

    private static Material Material(Color color)
    {
        Shader shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.color = color;
        return mat;
    }
}
#endif