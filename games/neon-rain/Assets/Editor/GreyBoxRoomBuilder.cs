using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

// Milestone 1 helper: builds the grey-box room scene from code, so every step is
// repeatable and readable. Run it from the menu: Neon Rain > Build Grey-Box Room.
// Everything it makes is an ordinary asset you can then edit by hand in the editor.
public static class GreyBoxRoomBuilder
{
    private const string ArtFolder = "Assets/Art";
    private const string TilesFolder = "Assets/Tiles";
    private const string ScenePath = "Assets/Scenes/GreyBox_Room01.unity";
    private const string GroundLayerName = "Ground";

    // Room size in tiles: 32 x 18 fills a 16:9 screen with camera size 9 (1 tile = 1 unit).
    private const int MinX = -16, MaxX = 15, MinY = -9, MaxY = 8;

    [MenuItem("Neon Rain/Build Grey-Box Room")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath) &&
            !EditorUtility.DisplayDialog("Grey-box room", ScenePath + " already exists. Rebuild it?", "Rebuild", "Cancel"))
            return;

        EnsureFolder(ArtFolder);
        EnsureFolder(TilesFolder);
        int groundLayer = EnsureLayer(GroundLayerName);

        // 1. Placeholder sprites: a plain white square (tinted per tile) and a circle for the test ball.
        Sprite square = CreateSprite(ArtFolder + "/Square.png", 16, circle: false);
        Sprite circle = CreateSprite(ArtFolder + "/Circle.png", 32, circle: true);

        // 2. Tiles: a Tile asset is "which sprite + which colour + which collider shape".
        Tile groundTile = CreateTile(TilesFolder + "/Ground.asset", square, new Color(0.36f, 0.38f, 0.45f), Tile.ColliderType.Grid);
        Tile backgroundTile = CreateTile(TilesFolder + "/Background.asset", square, new Color(0.09f, 0.10f, 0.16f), Tile.ColliderType.None);
        CreatePalette(groundTile, backgroundTile);

        // 3. Scene.
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        CreateCamera();
        CreateGlobalLight();

        var grid = new GameObject("Grid").AddComponent<Grid>();

        Tilemap background = CreateTilemap(grid, "Background", sortingOrder: -10);
        Tilemap ground = CreateTilemap(grid, "Ground", sortingOrder: 0);
        // Paint first, then add collision: a TilemapCollider2D built from code before the
        // tiles exist can end up with no shapes (the ball falls straight through).
        PaintRoom(ground, background, groundTile, backgroundTile);
        AddGroundCollision(ground, groundLayer);
        CreateTestBall(circle);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        Debug.Log("Neon Rain: grey-box room built at " + ScenePath + ". Press Play and watch the ball land.");
    }

    private static void PaintRoom(Tilemap ground, Tilemap background, Tile groundTile, Tile backgroundTile)
    {
        for (int x = MinX; x <= MaxX; x++)
            for (int y = MinY; y <= MaxY; y++)
                background.SetTile(new Vector3Int(x, y, 0), backgroundTile);

        // Floor: two tiles thick, with a 3-tile pit.
        for (int x = MinX; x <= MaxX; x++)
        {
            bool pit = x >= 3 && x <= 5;
            if (pit) continue;
            ground.SetTile(new Vector3Int(x, MinY, 0), groundTile);
            ground.SetTile(new Vector3Int(x, MinY + 1, 0), groundTile);
        }

        // Ceiling.
        for (int x = MinX; x <= MaxX; x++)
            ground.SetTile(new Vector3Int(x, MaxY, 0), groundTile);

        // Walls: the right wall has a 3-tile doorway just above the floor (a future room exit).
        for (int y = MinY; y <= MaxY; y++)
        {
            ground.SetTile(new Vector3Int(MinX, y, 0), groundTile);
            bool doorway = y >= MinY + 2 && y <= MinY + 4;
            if (!doorway) ground.SetTile(new Vector3Int(MaxX, y, 0), groundTile);
        }

        // Three platforms climbing left to right.
        PaintRow(ground, groundTile, -11, -7, -4);
        PaintRow(ground, groundTile, -3, 1, -1);
        PaintRow(ground, groundTile, 6, 10, 2);
    }

    private static void PaintRow(Tilemap map, Tile tile, int fromX, int toX, int y)
    {
        for (int x = fromX; x <= toX; x++) map.SetTile(new Vector3Int(x, y, 0), tile);
    }

    private static Tilemap CreateTilemap(Grid grid, string name, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(grid.transform, false);
        var map = go.AddComponent<Tilemap>();
        var renderer = go.AddComponent<TilemapRenderer>();
        renderer.sortingOrder = sortingOrder;
        return map;
    }

    private static void AddGroundCollision(Tilemap map, int groundLayer)
    {
        GameObject go = map.gameObject;
        go.layer = groundLayer;
        map.RefreshAllTiles();

        // One box per tile, then merged into a single outline by the CompositeCollider2D,
        // so a character sliding along the floor never catches on the seams between tiles.
        var tileCollider = go.AddComponent<TilemapCollider2D>();
        tileCollider.compositeOperation = Collider2D.CompositeOperation.Merge;

        var body = go.AddComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Static; // the level never moves
        var composite = go.AddComponent<CompositeCollider2D>();

        // Force the geometry to build now instead of on a later editor tick.
        tileCollider.ProcessTilemapChanges();
        composite.GenerateGeometry();
        Debug.Log("Neon Rain: ground collider has " + composite.shapeCount + " shapes.");
    }

    private static void CreateCamera()
    {
        var go = new GameObject("Main Camera") { tag = "MainCamera" };
        go.transform.position = new Vector3(0f, 0f, -10f);
        var cam = go.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 9f; // half the visible height: 18 tiles tall
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.02f, 0.02f, 0.05f);
        go.AddComponent<AudioListener>();
    }

    // URP 2D "lit" sprites need at least one 2D light to be visible. Added by type name
    // because Light2D lives in the URP 2D assembly.
    private static void CreateGlobalLight()
    {
        Type lightType = FindType("UnityEngine.Rendering.Universal.Light2D",
            "Unity.RenderPipelines.Universal.2D.Runtime", "Unity.RenderPipelines.Universal.Runtime");
        if (lightType == null)
        {
            Debug.LogWarning("Neon Rain: Light2D not found; add a Global Light 2D by hand.");
            return;
        }

        var go = new GameObject("Global Light 2D");
        var light = go.AddComponent(lightType);
        var so = new SerializedObject(light);
        var typeProp = so.FindProperty("m_LightType");
        if (typeProp != null) typeProp.intValue = 4; // Light2D.LightType.Global
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateTestBall(Sprite circle)
    {
        var go = new GameObject("Test Ball");
        go.transform.position = new Vector3(-9f, 5f, 0f); // above the left platform
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = circle;
        sr.color = new Color(0.2f, 0.95f, 1f); // neon cyan
        sr.sortingOrder = 10;
        go.AddComponent<Rigidbody2D>(); // Dynamic by default: gravity pulls it down
        go.AddComponent<CircleCollider2D>();
    }

    private static Sprite CreateSprite(string path, int size, bool circle)
    {
        if (!File.Exists(path))
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float r = size / 2f;
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    bool inside = !circle || new Vector2(x + 0.5f - r, y + 0.5f - r).magnitude <= r;
                    tex.SetPixel(x, y, inside ? Color.white : Color.clear);
                }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);
        }

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = size; // the whole image is exactly 1 world unit
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Tile CreateTile(string path, Sprite sprite, Color color, Tile.ColliderType colliderType)
    {
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(path);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            AssetDatabase.CreateAsset(tile, path);
        }
        tile.sprite = sprite;
        tile.color = color;
        tile.colliderType = colliderType;
        EditorUtility.SetDirty(tile);
        return tile;
    }

    // A Tile Palette is a prefab the Tile Palette window paints from. Created through
    // reflection so this script still compiles if the 2D Tilemap Editor package changes.
    private static void CreatePalette(Tile ground, Tile background)
    {
        string palettePath = TilesFolder + "/NeonRain Palette.prefab";
        if (File.Exists(palettePath)) return;

        Type utility = FindType("UnityEditor.Tilemaps.GridPaletteUtility", "Unity.2D.Tilemap.Editor");
        var create = utility?.GetMethods().FirstOrDefault(m => m.Name == "CreateNewPalette" && m.GetParameters().Length == 6);
        if (create == null)
        {
            Debug.LogWarning("Neon Rain: could not create the Tile Palette; make one in Window > 2D > Tile Palette.");
            return;
        }

        var paramTypes = create.GetParameters();
        object sizing = Enum.ToObject(paramTypes[3].ParameterType, 0); // Automatic
        var prefab = (GameObject)create.Invoke(null, new object[]
        {
            TilesFolder, "NeonRain Palette", GridLayout.CellLayout.Rectangle, sizing, Vector3.one, GridLayout.CellSwizzle.XYZ
        });
        if (prefab == null) return;

        string path = AssetDatabase.GetAssetPath(prefab);
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        Tilemap map = root.GetComponentInChildren<Tilemap>();
        map.SetTile(new Vector3Int(0, 0, 0), ground);
        map.SetTile(new Vector3Int(1, 0, 0), background);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static int EnsureLayer(string name)
    {
        int existing = LayerMask.NameToLayer(name);
        if (existing >= 0) return existing;

        var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty layers = tagManager.FindProperty("layers");
        for (int i = 6; i < layers.arraySize; i++) // 0-5 are Unity's built-in layers
        {
            SerializedProperty slot = layers.GetArrayElementAtIndex(i);
            if (!string.IsNullOrEmpty(slot.stringValue)) continue;
            slot.stringValue = name;
            tagManager.ApplyModifiedPropertiesWithoutUndo();
            return i;
        }
        throw new InvalidOperationException("No free layer slot for " + name);
    }

    private static Type FindType(string fullName, params string[] assemblyNames)
    {
        return assemblyNames.Select(a => Type.GetType(fullName + ", " + a)).FirstOrDefault(t => t != null);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }
}
