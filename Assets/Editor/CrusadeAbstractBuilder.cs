using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// EDITOR-ONLY HELPER (not part of the game itself).
// Creates the white shape sprites, the prefabs and the game scene in one click:
//   Menu bar -> Crusade Abstract -> Build Game Scene
// It also runs once by itself the first time the project is opened, if the scene does not exist yet.

[InitializeOnLoad]
public static class CrusadeAbstractBuilder
{
    private const string ArtFolder = "Assets/Art";
    private const string PrefabFolder = "Assets/Prefabs";
    private const string SceneFolder = "Assets/Scenes";
    private const string ScenePath = "Assets/Scenes/CrusadeAbstract.unity";
    private const string AutoBuildKey = "CrusadeAbstract_AutoBuildTried";

    static CrusadeAbstractBuilder()
    {
        EditorApplication.delayCall += AutoBuildOnce;
    }

    private static void AutoBuildOnce()
    {
        if (SessionState.GetBool(AutoBuildKey, false)) return;
        SessionState.SetBool(AutoBuildKey, true);

        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (File.Exists(ScenePath)) return;

        BuildScene();
    }

    [MenuItem("Crusade Abstract/Build Game Scene")]
    public static void BuildScene()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureFolder("Assets", "Art");
        EnsureFolder("Assets", "Prefabs");
        EnsureFolder("Assets", "Scenes");
        RemoveStep1Leftovers();

        // Create the new scene FIRST: switching scenes unloads unused assets,
        // which would break references to prefabs made before the switch.
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ---------- Sprites ----------
        Sprite square = MakeSprite("Square", 64, (x, y) => true);
        Sprite triangle = MakeSprite("Triangle", 64, InsideTriangle);
        Sprite circle = MakeSprite("Circle", 32, (x, y) => Dist(x, y) <= 0.5f);
        Sprite disc = MakeSprite("Disc", 64, (x, y) => Dist(x, y) <= 0.5f);
        Sprite spiral = MakeRainbowSpiral("RainbowSpiral", 128);
        Material material = MakeMaterial();

        // ---------- Prefabs ----------
        Bullet bulletPrefab = MakeBulletPrefab(circle, material);
        Enemy enemyPrefab = MakeEnemyPrefab(triangle, material);
        // Step 2: three CHILD classes of Pickup
        Pickup healthPack = MakePickupPrefab<HealthPack>("HealthPack", disc, material,
            new Color(0.2f, 1f, 0.35f), 25, 0.55f, 10f, 4f, 0.1f);
        Pickup mine = MakePickupPrefab<Mine>("Mine", disc, material,
            new Color(1f, 0.15f, 0.15f), 25, 0.55f, 14f, 9f, 0.15f);
        Pickup scoreOrb = MakePickupPrefab<ScoreOrb>("ScoreOrb", spiral, material,
            Color.white, 50, 0.6f, 8f, 5f, 0.2f);

        // ---------- Scene ----------
        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 6f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = Color.black;
        cameraObject.AddComponent<AudioListener>();

        GameObject playerObject = new GameObject("Player");
        playerObject.transform.localScale = Vector3.one * 0.6f;
        AddSprite(playerObject, square, material, 2);
        Rigidbody2D playerBody = playerObject.AddComponent<Rigidbody2D>();
        playerBody.bodyType = RigidbodyType2D.Dynamic;
        playerBody.gravityScale = 0f;
        playerBody.constraints = RigidbodyConstraints2D.FreezeRotation;
        playerBody.interpolation = RigidbodyInterpolation2D.Interpolate;
        playerBody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D playerCollider = playerObject.AddComponent<BoxCollider2D>();
        playerCollider.size = Vector2.one;
        PlayerController player = playerObject.AddComponent<PlayerController>();
        SetField(player, "bulletPrefab", bulletPrefab);

        // ---------- UI ----------
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();

        Text title = MakeText(canvasObject.transform, "Title", font, "CRUSADE ABSTRACT", 40,
            TextAnchor.UpperCenter, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(900f, 60f));
        title.color = new Color(1f, 1f, 1f, 0.85f);
        Text healthText = MakeText(canvasObject.transform, "HealthText", font, "HEALTH", 34,
            TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(40f, -30f), new Vector2(600f, 50f));
        Text weaponText = MakeText(canvasObject.transform, "WeaponText", font, "", 24,
            TextAnchor.UpperLeft, new Vector2(0f, 1f), new Vector2(40f, -80f), new Vector2(600f, 40f));
        weaponText.color = new Color(1f, 1f, 1f, 0.6f);
        Text scoreText = MakeText(canvasObject.transform, "ScoreText", font, "SCORE", 34,
            TextAnchor.UpperRight, new Vector2(1f, 1f), new Vector2(-40f, -30f), new Vector2(600f, 50f));
        Text messageText = MakeText(canvasObject.transform, "MessageText", font, "", 40,
            TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, -230f), new Vector2(1400f, 300f));

        // ---------- Managers ----------
        GameObject managerObject = new GameObject("GameManager");
        GameManager gameManager = managerObject.AddComponent<GameManager>();
        SetField(gameManager, "player", player);
        SetField(gameManager, "healthText", healthText);
        SetField(gameManager, "scoreText", scoreText);
        SetField(gameManager, "weaponText", weaponText);
        SetField(gameManager, "messageText", messageText);

        GameObject enemySpawnerObject = new GameObject("EnemySpawner");
        EnemySpawner enemySpawner = enemySpawnerObject.AddComponent<EnemySpawner>();
        SetField(enemySpawner, "enemyPrefab", enemyPrefab);
        SetField(enemySpawner, "player", player);
        SetField(enemySpawner, "gameManager", gameManager);

        GameObject pickupSpawnerObject = new GameObject("PickupSpawner");
        PickupSpawner pickupSpawner = pickupSpawnerObject.AddComponent<PickupSpawner>();
        SetArray(pickupSpawner, "pickupPrefabs", new Object[] { healthPack, mine, scoreOrb });
        SetField(pickupSpawner, "player", player);
        SetField(pickupSpawner, "gameManager", gameManager);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        PlayerSettings.productName = "Crusade Abstract";
        AssetDatabase.SaveAssets();

        Debug.Log("Crusade Abstract: scene built at " + ScenePath + ". Press Play!");
    }

    // ================= Prefabs =================

    private static Bullet MakeBulletPrefab(Sprite sprite, Material material)
    {
        GameObject go = new GameObject("Bullet");
        go.transform.localScale = Vector3.one * 0.25f;
        AddSprite(go, sprite, material, 1);
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Dynamic;
        body.gravityScale = 0f;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        CircleCollider2D collider = go.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.5f;
        go.AddComponent<Bullet>();
        return SavePrefab(go, "Bullet").GetComponent<Bullet>();
    }

    private static Enemy MakeEnemyPrefab(Sprite sprite, Material material)
    {
        GameObject go = new GameObject("Enemy");
        go.transform.localScale = Vector3.one * 0.7f;
        AddSprite(go, sprite, material, 1);
        Rigidbody2D body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        // Solid collider (not a trigger): two triggers never detect each other in 2D,
        // and the bullets are triggers.
        CircleCollider2D collider = go.AddComponent<CircleCollider2D>();
        collider.isTrigger = false;
        collider.radius = 0.4f;
        go.AddComponent<Enemy>();
        return SavePrefab(go, "Enemy").GetComponent<Enemy>();
    }

    private static Pickup MakePickupPrefab<T>(string name, Sprite sprite, Material material, Color color,
        int amount, float scale, float lifetime, float pulseSpeed, float pulseSize) where T : Pickup
    {
        GameObject go = new GameObject(name);
        go.transform.localScale = Vector3.one * scale;
        AddSprite(go, sprite, material, 0);
        CircleCollider2D collider = go.AddComponent<CircleCollider2D>();
        collider.isTrigger = true;
        collider.radius = 0.5f;
        T pickup = go.AddComponent<T>();

        SerializedObject so = new SerializedObject(pickup);
        so.FindProperty("amount").intValue = amount;
        so.FindProperty("color").colorValue = color;
        so.FindProperty("lifetime").floatValue = lifetime;
        so.FindProperty("pulseSpeed").floatValue = pulseSpeed;
        so.FindProperty("pulseSize").floatValue = pulseSize;
        so.ApplyModifiedPropertiesWithoutUndo();

        return SavePrefab(go, name).GetComponent<Pickup>();
    }

    // Removes what Step 2 replaced (the old HealthPickup script, prefab and ring sprite)
    private static void RemoveStep1Leftovers()
    {
        string[] oldAssets =
        {
            PrefabFolder + "/HealthPickup.prefab",
            ArtFolder + "/Ring.png",
            "Assets/Scripts/HealthPickup.cs"
        };
        foreach (string path in oldAssets)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }
        }
    }

    private static GameObject SavePrefab(GameObject go, string name)
    {
        string path = PrefabFolder + "/" + name + ".prefab";
        PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        AssetDatabase.ImportAsset(path);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    // ================= Helpers =================

    private static void AddSprite(GameObject go, Sprite sprite, Material material, int order)
    {
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = Color.white;
        renderer.sortingOrder = order;
        if (material != null) renderer.sharedMaterial = material;
    }

    private static void SetField(Object target, string fieldName, Object value)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty property = so.FindProperty(fieldName);
        if (property == null)
        {
            Debug.LogError("Crusade Abstract builder: field '" + fieldName + "' not found on " + target.GetType().Name);
            return;
        }
        property.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetArray(Object target, string fieldName, Object[] values)
    {
        SerializedObject so = new SerializedObject(target);
        SerializedProperty property = so.FindProperty(fieldName);
        property.arraySize = values.Length;
        for (int i = 0; i < values.Length; i++)
        {
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Text MakeText(Transform parent, string name, Font font, string content, int size,
        TextAnchor alignment, Vector2 anchor, Vector2 position, Vector2 boxSize)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        RectTransform rect = go.AddComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = boxSize;
        Text text = go.AddComponent<Text>();
        text.font = font;
        text.text = content;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static Material MakeMaterial()
    {
        string path = ArtFolder + "/WhiteUnlit.mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) return null;

        Material material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    private delegate bool ShapeTest(float x, float y);

    // Draws a white anti-aliased shape into a PNG and imports it as a Sprite (1 unit wide)
    private static Sprite MakeSprite(string name, int size, ShapeTest inside)
    {
        string path = ArtFolder + "/" + name + ".png";
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        const int samples = 4;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                int hits = 0;
                for (int sy = 0; sy < samples; sy++)
                {
                    for (int sx = 0; sx < samples; sx++)
                    {
                        float x = (px + (sx + 0.5f) / samples) / size;
                        float y = (py + (sy + 0.5f) / samples) / size;
                        if (inside(x, y)) hits++;
                    }
                }
                float alpha = hits / (float)(samples * samples);
                texture.SetPixel(px, py, new Color(1f, 1f, 1f, alpha));
            }
        }

        return SaveSprite(path, texture, size);
    }

    // A rainbow spiral: the hue changes with the angle and the distance from the center
    private static Sprite MakeRainbowSpiral(string name, int size)
    {
        string path = ArtFolder + "/" + name + ".png";
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        const int samples = 4;

        for (int py = 0; py < size; py++)
        {
            for (int px = 0; px < size; px++)
            {
                int hits = 0;
                for (int sy = 0; sy < samples; sy++)
                {
                    for (int sx = 0; sx < samples; sx++)
                    {
                        float sxp = (px + (sx + 0.5f) / samples) / size;
                        float syp = (py + (sy + 0.5f) / samples) / size;
                        if (Dist(sxp, syp) <= 0.5f) hits++;
                    }
                }
                float x = (px + 0.5f) / size - 0.5f;
                float y = (py + 0.5f) / size - 0.5f;
                float angle = Mathf.Atan2(y, x) / (2f * Mathf.PI) + 0.5f;
                float radius = Mathf.Sqrt(x * x + y * y);
                float hue = Mathf.Repeat(angle * 2f + radius * 4f, 1f);
                Color c = Color.HSVToRGB(hue, 1f, 1f);
                c.a = hits / (float)(samples * samples);
                texture.SetPixel(px, py, c);
            }
        }

        return SaveSprite(path, texture, size);
    }

    private static Sprite SaveSprite(string path, Texture2D texture, int size)
    {
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = size;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    // Triangle pointing to the right (+X), so transform.right is its "nose"
    private static bool InsideTriangle(float x, float y)
    {
        Vector2 a = new Vector2(0.06f, 0.1f);
        Vector2 b = new Vector2(0.06f, 0.9f);
        Vector2 c = new Vector2(0.96f, 0.5f);
        Vector2 p = new Vector2(x, y);
        float d1 = Cross(p, a, b);
        float d2 = Cross(p, b, c);
        float d3 = Cross(p, c, a);
        bool hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
        bool hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;
        return !(hasNegative && hasPositive);
    }

    private static float Cross(Vector2 p, Vector2 a, Vector2 b)
    {
        return (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
    }

    private static float Dist(float x, float y)
    {
        float dx = x - 0.5f;
        float dy = y - 0.5f;
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    private static void EnsureFolder(string parent, string name)
    {
        if (!AssetDatabase.IsValidFolder(parent + "/" + name))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
