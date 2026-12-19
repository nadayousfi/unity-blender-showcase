#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Builds the sample Crystal Arena scene from Unity primitives.</summary>
public static class CrystalArenaBuilder
{
    private const string SceneFolder = "Assets/Scenes";
    private const string MaterialsFolder = "Assets/Materials";
    private const string ScenePath = SceneFolder + "/CrystalArena.unity";
    private const int CrystalCount = 8;

    [MenuItem("Tools/Crystal Arena/Build Demo Scene")]
    public static void Build()
    {
        EnsureProjectFolders();

        Scene scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single);

        ConfigureLighting();
        CreateArenaGround();
        GameObject player = CreatePlayer();
        CreateFollowCamera(player.transform);
        CrystalGameManager manager = CreateGameManager();
        CreateCollectibles();
        CreateScoreHud(manager);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();

        Debug.Log($"Crystal Arena scene generated at {ScenePath}.");
    }

    private static void EnsureProjectFolders()
    {
        CreateFolderIfMissing("Assets", "Scenes");
        CreateFolderIfMissing("Assets", "Materials");
        AssetDatabase.Refresh();
    }

    private static void CreateFolderIfMissing(string parent, string folderName)
    {
        string path = parent + "/" + folderName;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private static void ConfigureLighting()
    {
        RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.68f);

        GameObject lightObject = new GameObject("Directional Light");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.25f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void CreateArenaGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Arena Ground";
        ground.transform.position = new Vector3(0f, -0.5f, 0f);
        ground.transform.localScale = new Vector3(18f, 1f, 18f);
        ground.GetComponent<Renderer>().sharedMaterial =
            GetOrCreateMaterial("ArenaGround", new Color(0.12f, 0.16f, 0.22f));
    }

    private static GameObject CreatePlayer()
    {
        GameObject player = new GameObject("Crystal Explorer");
        player.tag = "Player";
        player.transform.position = new Vector3(0f, 1f, 0f);

        CharacterController controller = player.AddComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.35f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        player.AddComponent<CrystalPlayerController>();
        return player;
    }

    private static void CreateFollowCamera(Transform player)
    {
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.fieldOfView = 60f;

        cameraObject.AddComponent<AudioListener>();
        SimpleFollowCamera followCamera = cameraObject.AddComponent<SimpleFollowCamera>();
        followCamera.SetTarget(player);
        cameraObject.transform.position = new Vector3(0f, 5f, -7f);
    }

    private static CrystalGameManager CreateGameManager()
    {
        return new GameObject("Game Manager").AddComponent<CrystalGameManager>();
    }

    private static void CreateCollectibles()
    {
        Material crystalMaterial =
            GetOrCreateMaterial("Crystal", new Color(0.1f, 0.85f, 1f));

        for (int index = 0; index < CrystalCount; index++)
        {
            float angle = index * Mathf.PI * 2f / CrystalCount;
            Vector3 position = new Vector3(
                Mathf.Cos(angle) * 5f,
                1.2f,
                Mathf.Sin(angle) * 5f);

            GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            crystal.name = $"Crystal {index + 1}";
            crystal.transform.position = position;
            crystal.transform.localScale = Vector3.one * 0.75f;
            crystal.GetComponent<Renderer>().sharedMaterial = crystalMaterial;
            crystal.GetComponent<Collider>().isTrigger = true;

            Rigidbody body = crystal.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            crystal.AddComponent<CrystalCollectible>();
        }
    }

    private static void CreateScoreHud(CrystalGameManager manager)
    {
        GameObject canvasObject = new GameObject("HUD");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObject.AddComponent<CanvasScaler>();
        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject textObject = new GameObject("ScoreText");
        textObject.transform.SetParent(canvasObject.transform, false);
        Text label = textObject.AddComponent<Text>();
        label.text = "Crystals: 0";
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 26;
        label.color = Color.white;
        label.alignment = TextAnchor.UpperLeft;

        RectTransform rect = label.rectTransform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(260f, 50f);

        ScoreDisplay display = textObject.AddComponent<ScoreDisplay>();
        display.SetGameManagerReference(manager);
    }

    private static Material GetOrCreateMaterial(string materialName, Color color)
    {
        string path = $"{MaterialsFolder}/{materialName}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material != null)
        {
            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        Shader shader = Shader.Find("Standard");
        if (shader == null)
        {
            throw new InvalidOperationException(
                "The Standard shader is unavailable. This builder targets the Built-in Render Pipeline.");
        }

        material = new Material(shader)
        {
            name = materialName,
            color = color
        };

        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
#endif
