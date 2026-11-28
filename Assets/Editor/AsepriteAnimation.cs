using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using EternalEchoes.Enemies;

// Turns an imported .aseprite into clips our prefabs can play. The importer animates a child of its own
// generated prefab; our prefabs keep the SpriteRenderer on the root, so clips are copied root-bound.
public static class AsepriteAnimation
{
    public static readonly EditorCurveBinding SpriteBinding =
        EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");

    public static AnimationClip[] ImportClips(string asepritePath, string outDir, string prefix)
    {
        AssetDatabase.ImportAsset(asepritePath, ImportAssetOptions.ForceUpdate); // re-applies AsepriteImportDefaults
        if (!Directory.Exists(outDir)) Directory.CreateDirectory(outDir);
        return AssetDatabase.LoadAllAssetsAtPath(asepritePath).OfType<AnimationClip>()
            .Select(c => RootBoundCopy(c, $"{outDir}/{prefix}_{c.name}.anim")).ToArray();
    }

    /// <summary>Sprite + Animator with one state per Aseprite tag; "Idle" (or the first tag) is the default.</summary>
    public static void Animate(GameObject go, string asepritePath, string name, string animDir)
    {
        var clips = ImportClips(asepritePath, animDir, name);
        string Tag(AnimationClip c) => c.name.Substring(name.Length + 1); // assets are <name>_<tag>
        var idle = clips.FirstOrDefault(c => Tag(c) == "Idle") ?? clips[0];
        go.GetComponent<SpriteRenderer>().sprite = FirstSprite(idle);

        string controllerPath = $"{animDir}/{name}.controller";
        if (File.Exists(controllerPath)) AssetDatabase.DeleteAsset(controllerPath);
        var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        var machine = controller.layers[0].stateMachine;
        foreach (var clip in clips)
        {
            var state = machine.AddState(Tag(clip));
            state.motion = clip;
            if (clip == idle) machine.defaultState = state;
        }
        EditorUtility.SetDirty(controller);

        var animator = go.GetComponent<Animator>();
        if (animator == null) animator = go.AddComponent<Animator>(); // not ??: Unity fake-null
        animator.runtimeAnimatorController = controller;
    }

    public static Sprite FirstSprite(AnimationClip clip) =>
        AnimationUtility.GetObjectReferenceCurve(clip, SpriteBinding)[0].value as Sprite;

    private static AnimationClip RootBoundCopy(AnimationClip source, string path)
    {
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
}

// M9.3: enemy prefabs play their Aseprite tags (Idle/Move/Attack/Death) through EnemyAnimator.
public static class EnemyArt
{
    public static readonly string[] Enemies = { "SkeletonSentinel", "ShadowStalker", "VoidAcolyte", "RuinedWarden", "AbyssalSovereign" };
    private const string AnimDir = "Assets/Art/Animations/Enemies";

    public static void Apply(GameObject go, string enemy) =>
        Wire(go, $"Assets/Art/Sprites/Enemies/{enemy}.aseprite", enemy, go.GetComponent<EnemyAI>() != null);

    public static void ApplyProjectile(GameObject go) =>
        Wire(go, "Assets/Art/Sprites/Effects/EnemyProjectile.aseprite", "EnemyProjectile", false);

    [MenuItem("Eternal Echoes/Setup/Apply Enemy Art")]
    public static void ApplyToPrefabs()
    {
        foreach (string enemy in Enemies) Patch($"Assets/Prefabs/Enemies/{enemy}.prefab", go => Apply(go, enemy));
        Patch("Assets/Prefabs/Enemies/EnemyProjectile.prefab", ApplyProjectile);
        AssetDatabase.SaveAssets();
        Debug.Log("[EnemyArt] Completed successfully.");
        if (Application.isBatchMode) EditorApplication.Exit(0);
    }

    private static void Patch(string prefabPath, System.Action<GameObject> apply)
    {
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            apply(root);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static void Wire(GameObject go, string asepritePath, string name, bool stateDriven)
    {
        AsepriteAnimation.Animate(go, asepritePath, name, AnimDir);
        if (stateDriven && go.GetComponent<EnemyAnimator>() == null) go.AddComponent<EnemyAnimator>();
    }
}
