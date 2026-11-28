using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using EternalEchoes.Movement;

// Builds the player Animator from the Aseprite hero: one MoveX/MoveY blend tree per state
// (down / up / side; left = side + PlayerAnimator flipX), Dead as a single clip.
public static class PlayerAnimationSetup
{
    private const string HeroPath = "Assets/Art/Sprites/Characters/Hero.aseprite";
    private const string AnimDir = "Assets/Art/Animations/Player";
    private const string ControllerPath = "Assets/Art/Animations/Player/PlayerAnimatorController.controller";
    private const string PlayerPrefabPath = "Assets/Prefabs/Player/Player.prefab";

    private static readonly string[] DirectionalStates = { "Idle", "Walk", "Attack", "Dodge", "Hurt" };

    [MenuItem("Eternal Echoes/Setup/Setup Player Animations")]
    public static void Execute()
    {
        AssetDatabase.ImportAsset(HeroPath, ImportAssetOptions.ForceUpdate); // re-applies AsepriteImportDefaults
        var imported = AssetDatabase.LoadAllAssetsAtPath(HeroPath).OfType<AnimationClip>().ToArray();
        if (imported.Length == 0)
        {
            Debug.LogError($"[PlayerAnimationSetup] No animation tags imported from {HeroPath}.");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        if (!Directory.Exists(AnimDir)) Directory.CreateDirectory(AnimDir);
        AnimationClip Clip(string tag) => RootBoundCopy(imported.First(c => c.name == tag));

        var controller = BuildController(Clip);
        var firstSprite = AnimationUtility.GetObjectReferenceCurve(Clip("Idle_Down"), SpriteBinding)[0].value as Sprite;
        WirePlayerPrefab(controller, firstSprite);

        AssetDatabase.SaveAssets();
        Debug.Log("[PlayerAnimationSetup] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static EditorCurveBinding SpriteBinding =>
        EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");

    // The importer animates a child of its own prefab; the Player keeps its SpriteRenderer on the root.
    private static AnimationClip RootBoundCopy(AnimationClip source)
    {
        string path = $"{AnimDir}/Hero_{source.name}.anim";
        var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (clip == null)
        {
            clip = new AnimationClip();
            AssetDatabase.CreateAsset(clip, path);
        }

        clip.ClearCurves();
        clip.frameRate = source.frameRate;
        var sourceBinding = AnimationUtility.GetObjectReferenceCurveBindings(source)
            .First(b => b.type == typeof(SpriteRenderer) && b.propertyName == "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, SpriteBinding, AnimationUtility.GetObjectReferenceCurve(source, sourceBinding));
        AnimationUtility.SetAnimationClipSettings(clip, AnimationUtility.GetAnimationClipSettings(source));
        EditorUtility.SetDirty(clip);
        return clip;
    }

    private static AnimatorController BuildController(System.Func<string, AnimationClip> clip)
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
        var states = DirectionalStates.ToDictionary(n => n, n =>
        {
            var state = root.AddState(n);
            state.motion = DirectionalTree(controller, n, clip);
            return state;
        });
        var idle = states["Idle"];
        var walk = states["Walk"];
        root.defaultState = idle;

        var dead = root.AddState("Dead");
        dead.motion = clip("Dead");

        var toWalk = idle.AddTransition(walk);
        toWalk.hasExitTime = false;
        toWalk.duration = 0f;
        toWalk.AddCondition(AnimatorConditionMode.If, 0f, "IsMoving");

        var toIdle = walk.AddTransition(idle);
        toIdle.hasExitTime = false;
        toIdle.duration = 0f;
        toIdle.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsMoving");

        AddTriggerState(root, states["Attack"], idle, "Attack");
        AddTriggerState(root, states["Dodge"], idle, "Dodge");
        AddTriggerState(root, states["Hurt"], idle, "Hurt");

        var toDead = root.AddAnyStateTransition(dead);
        toDead.hasExitTime = false;
        toDead.duration = 0f;
        toDead.canTransitionToSelf = false;
        toDead.AddCondition(AnimatorConditionMode.If, 0f, "IsDead");

        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static BlendTree DirectionalTree(AnimatorController controller, string state, System.Func<string, AnimationClip> clip)
    {
        var tree = new BlendTree
        {
            name = state,
            blendType = BlendTreeType.SimpleDirectional2D,
            blendParameter = "MoveX",
            blendParameterY = "MoveY",
            useAutomaticThresholds = false,
            hideFlags = HideFlags.HideInHierarchy
        };
        AssetDatabase.AddObjectToAsset(tree, controller);
        tree.AddChild(clip($"{state}_Down"), new Vector2(0f, -1f));
        tree.AddChild(clip($"{state}_Up"), new Vector2(0f, 1f));
        var side = clip($"{state}_Side");
        tree.AddChild(side, new Vector2(1f, 0f));
        tree.AddChild(side, new Vector2(-1f, 0f));
        return tree;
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

            if (prefabRoot.GetComponent<PlayerAnimator>() == null) prefabRoot.AddComponent<PlayerAnimator>();

            PrefabUtility.SaveAsPrefabAsset(prefabRoot, PlayerPrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }
    }
}
