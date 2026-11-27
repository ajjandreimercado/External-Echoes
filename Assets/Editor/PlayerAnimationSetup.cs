using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using EternalEchoes.Movement;

public static class PlayerAnimationSetup
{
    private const string SheetPath = "Assets/Art/Sprites/Characters/PlayerSheetPlaceholder.png";
    private const string AnimDir = "Assets/Art/Animations/Player";
    private const string ControllerPath = "Assets/Art/Animations/Player/PlayerAnimatorController.controller";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";

    private static readonly string[] FrameNames = { "Idle", "Walk", "Attack", "Dodge", "Hurt", "Dead" };

    [MenuItem("Eternal Echoes/Setup/Setup Player Animations")]
    public static void Execute()
    {
        Debug.Log("[PlayerAnimationSetup] Creating [PLACEHOLDER] sprite sheet, clips, and AnimatorController...");

        CreateAndSlicePlaceholderSheet();
        EnsureDirectory(AnimDir);

        var sprites = AssetDatabase.LoadAllAssetsAtPath(SheetPath).OfType<Sprite>().ToArray();
        if (sprites.Length < FrameNames.Length)
        {
            Debug.LogError($"[PlayerAnimationSetup] Expected {FrameNames.Length} sliced sprites, found {sprites.Length}.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var clips = new AnimationClip[FrameNames.Length];
        for (int i = 0; i < FrameNames.Length; i++)
        {
            Sprite sprite = sprites.FirstOrDefault(s => s.name == $"Player_{FrameNames[i]}") ?? sprites[i];
            bool loop = FrameNames[i] == "Idle" || FrameNames[i] == "Walk";
            float duration = FrameNames[i] == "Attack" || FrameNames[i] == "Dodge" || FrameNames[i] == "Hurt" ? 0.2f : 0.25f;
            clips[i] = CreateSpriteClip($"{AnimDir}/Player_{FrameNames[i]}.anim", sprite, loop, duration);
        }

        var controller = BuildAnimatorController(clips);
        WirePlayerPrefab(controller, sprites[0]);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[PlayerAnimationSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void CreateAndSlicePlaceholderSheet()
    {
        EnsureDirectory(Path.GetDirectoryName(SheetPath));
        int frameCount = FrameNames.Length;
        var tex = new Texture2D(16 * frameCount, 16, TextureFormat.RGBA32, false);
        var clear = new Color32(0, 0, 0, 0);
        var outline = new Color32(22, 16, 36, 255);
        var accents = new[]
        {
            new Color32(104, 66, 168, 255),  // Idle: violet
            new Color32(130, 88, 198, 255),  // Walk: bright violet
            new Color32(212, 175, 95, 255),  // Attack: muted gold
            new Color32(95, 185, 220, 255),  // Dodge: cyan dash
            new Color32(215, 65, 85, 255),   // Hurt: crimson
            new Color32(75, 70, 88, 255)     // Dead: ash grey
        };

        for (int f = 0; f < frameCount; f++)
        {
            int xOffset = f * 16;
            for (int y = 0; y < 16; y++)
            {
                for (int x = 0; x < 16; x++)
                {
                    bool inBody = f == 5
                        ? (x >= 2 && x <= 13 && y >= 2 && y <= 7) // Dead: fallen horizontal
                        : (x >= 4 && x <= 11 && y >= 2 && y <= 13);
                    bool isBorder = inBody && (f == 5
                        ? (x == 2 || x == 13 || y == 2 || y == 7)
                        : (x == 4 || x == 11 || y == 2 || y == 13));
                    tex.SetPixel(xOffset + x, y, !inBody ? clear : (isBorder ? outline : accents[f]));
                }
            }
        }

        tex.Apply();
        File.WriteAllBytes(SheetPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(SheetPath, ImportAssetOptions.ForceUpdate);

        var importer = AssetImporter.GetAtPath(SheetPath) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit = 16;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
        dataProvider.InitSpriteEditorDataProvider();

        var rects = new SpriteRect[frameCount];
        for (int i = 0; i < frameCount; i++)
        {
            rects[i] = new SpriteRect
            {
                name = $"Player_{FrameNames[i]}",
                rect = new Rect(i * 16, 0, 16, 16),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                spriteID = GUID.Generate()
            };
        }

        dataProvider.SetSpriteRects(rects);
        dataProvider.Apply();
        importer.SaveAndReimport();
    }

    private static AnimationClip CreateSpriteClip(string path, Sprite sprite, bool loop, float duration)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip { frameRate = 12f };
            AssetDatabase.CreateAsset(clip, path);
        }

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        var binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
        var keyframes = new[]
        {
            new ObjectReferenceKeyframe { time = 0f, value = sprite },
            new ObjectReferenceKeyframe { time = duration, value = sprite }
        };
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimatorController BuildAnimatorController(AnimationClip[] clips)
    {
        if (File.Exists(ControllerPath)) AssetDatabase.DeleteAsset(ControllerPath);

        var controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
        controller.AddParameter("IsMoving", AnimatorControllerParameterType.Bool);
        controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
        controller.AddParameter("MoveY", AnimatorControllerParameterType.Float);
        controller.AddParameter("Attack", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Dodge", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Hurt", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("IsDead", AnimatorControllerParameterType.Bool);

        var root = controller.layers[0].stateMachine;
        var idle = root.AddState("Idle");
        idle.motion = clips[0];
        root.defaultState = idle;

        var walk = root.AddState("Walk");
        walk.motion = clips[1];

        var attack = root.AddState("Attack");
        attack.motion = clips[2];

        var dodge = root.AddState("Dodge");
        dodge.motion = clips[3];

        var hurt = root.AddState("Hurt");
        hurt.motion = clips[4];

        var dead = root.AddState("Dead");
        dead.motion = clips[5];

        var toWalk = idle.AddTransition(walk);
        toWalk.hasExitTime = false;
        toWalk.duration = 0f;
        toWalk.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");

        var toIdle = walk.AddTransition(idle);
        toIdle.hasExitTime = false;
        toIdle.duration = 0f;
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");

        AddTriggerState(root, attack, idle, "Attack");
        AddTriggerState(root, dodge, idle, "Dodge");
        AddTriggerState(root, hurt, idle, "Hurt");

        var toDead = root.AddAnyStateTransition(dead);
        toDead.hasExitTime = false;
        toDead.duration = 0f;
        toDead.canTransitionToSelf = false;
        toDead.AddCondition(AnimatorConditionMode.If, 0f, "IsDead");

        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void AddTriggerState(AnimatorStateMachine root, AnimatorState state, AnimatorState returnState, string trigger)
    {
        var enter = root.AddAnyStateTransition(state);
        enter.hasExitTime = false;
        enter.duration = 0f;
        enter.canTransitionToSelf = false;
        enter.AddCondition(AnimatorConditionMode.If, 0f, trigger);

        var exit = state.AddTransition(returnState);
        exit.hasExitTime = true;
        exit.exitTime = 1f;
        exit.duration = 0f;
    }

    private static void WirePlayerPrefab(AnimatorController controller, Sprite defaultSprite)
    {
        var prefabRoot = PrefabUtility.LoadPrefabContents(PlayerPrefabPath);
        try
        {
            var sr = prefabRoot.GetComponent<SpriteRenderer>();
            if (sr != null && defaultSprite != null) sr.sprite = defaultSprite;

            var animator = prefabRoot.GetComponent<Animator>();
            if (animator == null) animator = prefabRoot.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;

            if (prefabRoot.GetComponent<PlayerAnimator>() == null)
            {
                prefabRoot.AddComponent<PlayerAnimator>();
            }

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }
    }

    private static void EnsureDirectory(string dir)
    {
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }
}
