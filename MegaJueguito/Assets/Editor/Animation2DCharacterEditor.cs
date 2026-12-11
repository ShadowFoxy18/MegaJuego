using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

[CustomEditor(typeof(Animation2DCharacter))]
public class Animation2DCharacterEditor : Editor
{
    private const float MagaStateSpeed = 0.34f;
    private const float MagaTransitionDuration = 0.25f;

    private SerializedProperty movementScript;
    private SerializedProperty animatorController;
    private SerializedProperty oneSide;
    private SerializedProperty frontIdleAnimation;
    private SerializedProperty rightIdleAnimation;
    private SerializedProperty leftIdleAnimation;
    private SerializedProperty backIdleAnimation;
    private SerializedProperty frontMovementAnimation;
    private SerializedProperty rightMovementAnimation;
    private SerializedProperty leftMovementAnimation;
    private SerializedProperty backMovementAnimation;

    private void OnEnable()
    {
        movementScript = serializedObject.FindProperty("movementScript");
        animatorController = serializedObject.FindProperty("animatorController");
        oneSide = serializedObject.FindProperty("oneSide");
        frontIdleAnimation = serializedObject.FindProperty("frontIdleAnimation");
        rightIdleAnimation = serializedObject.FindProperty("rightIdleAnimation");
        leftIdleAnimation = serializedObject.FindProperty("leftIdleAnimation");
        backIdleAnimation = serializedObject.FindProperty("backIdleAnimation");
        frontMovementAnimation = serializedObject.FindProperty("frontMovementAnimation");
        rightMovementAnimation = serializedObject.FindProperty("rightMovementAnimation");
        leftMovementAnimation = serializedObject.FindProperty("leftMovementAnimation");
        backMovementAnimation = serializedObject.FindProperty("backMovementAnimation");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        EditorGUILayout.PropertyField(movementScript, new GUIContent("Script de movimiento"));
        EditorGUILayout.PropertyField(animatorController, new GUIContent("Animator Controller"));
        EditorGUILayout.PropertyField(oneSide, new GUIContent("One Side"));

        bool hasAllClips = HasAllClips(oneSide.boolValue);
        if (!hasAllClips)
            EditorGUILayout.HelpBox(oneSide.boolValue
                ? "Asigna Frente, Espalda y un solo lado (derecho o izquierdo) para Idle y movimiento. El opuesto se creará con Flip X."
                : "Asigna los cuatro clips Idle y los cuatro clips de movimiento para crear el Animator.", MessageType.Info);

        using (new EditorGUI.DisabledScope(!hasAllClips || EditorApplication.isPlaying))
        {
            if (GUILayout.Button("Crear Animator con estos clips"))
            {
                serializedObject.ApplyModifiedProperties();
                CreateAnimator((Animation2DCharacter)target);
                GUIUtility.ExitGUI();
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Idle por dirección", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(frontIdleAnimation, new GUIContent("Frente"));
        EditorGUILayout.PropertyField(rightIdleAnimation, new GUIContent("Lado derecho"));
        EditorGUILayout.PropertyField(leftIdleAnimation, new GUIContent("Lado izquierdo"));
        EditorGUILayout.PropertyField(backIdleAnimation, new GUIContent("Espalda"));

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Movimiento por dirección", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(frontMovementAnimation, new GUIContent("Frente"));
        EditorGUILayout.PropertyField(rightMovementAnimation, new GUIContent("Lado derecho"));
        EditorGUILayout.PropertyField(leftMovementAnimation, new GUIContent("Lado izquierdo"));
        EditorGUILayout.PropertyField(backMovementAnimation, new GUIContent("Espalda"));

        serializedObject.ApplyModifiedProperties();
    }

    private bool HasAllClips(bool useOneSide)
    {
        bool commonClips = frontIdleAnimation.objectReferenceValue != null
            && backIdleAnimation.objectReferenceValue != null
            && frontMovementAnimation.objectReferenceValue != null
            && backMovementAnimation.objectReferenceValue != null;
        if (!useOneSide)
            return commonClips
                && rightIdleAnimation.objectReferenceValue != null
                && leftIdleAnimation.objectReferenceValue != null
                && rightMovementAnimation.objectReferenceValue != null
                && leftMovementAnimation.objectReferenceValue != null;

        bool oneIdleSide = (rightIdleAnimation.objectReferenceValue != null) ^ (leftIdleAnimation.objectReferenceValue != null);
        bool oneMoveSide = (rightMovementAnimation.objectReferenceValue != null) ^ (leftMovementAnimation.objectReferenceValue != null);
        return commonClips && oneIdleSide && oneMoveSide;
    }

    private void CreateAnimator(Animation2DCharacter character)
    {
        AnimationClip frontIdle = (AnimationClip)frontIdleAnimation.objectReferenceValue;
        AnimationClip rightIdle = (AnimationClip)rightIdleAnimation.objectReferenceValue;
        AnimationClip leftIdle = (AnimationClip)leftIdleAnimation.objectReferenceValue;
        AnimationClip backIdle = (AnimationClip)backIdleAnimation.objectReferenceValue;
        AnimationClip frontMove = (AnimationClip)frontMovementAnimation.objectReferenceValue;
        AnimationClip rightMove = (AnimationClip)rightMovementAnimation.objectReferenceValue;
        AnimationClip leftMove = (AnimationClip)leftMovementAnimation.objectReferenceValue;
        AnimationClip backMove = (AnimationClip)backMovementAnimation.objectReferenceValue;

        string sourceFolder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(frontIdle));
        if (string.IsNullOrEmpty(sourceFolder) || !sourceFolder.StartsWith("Assets"))
            sourceFolder = "Assets";

        if (oneSide.boolValue)
        {
            string generatedFolder = EnsureGeneratedFolder(frontIdle);
            frontIdle = CreateFlipClip(frontIdle, false, generatedFolder);
            backIdle = CreateFlipClip(backIdle, false, generatedFolder);
            frontMove = CreateFlipClip(frontMove, false, generatedFolder);
            backMove = CreateFlipClip(backMove, false, generatedFolder);

            if (rightIdle != null)
            {
                rightIdle = CreateFlipClip(rightIdle, false, generatedFolder);
                leftIdle = CreateFlipClip((AnimationClip)rightIdleAnimation.objectReferenceValue, true, generatedFolder);
            }
            else
            {
                leftIdle = CreateFlipClip(leftIdle, false, generatedFolder);
                rightIdle = CreateFlipClip((AnimationClip)leftIdleAnimation.objectReferenceValue, true, generatedFolder);
            }

            if (rightMove != null)
            {
                rightMove = CreateFlipClip(rightMove, false, generatedFolder);
                leftMove = CreateFlipClip((AnimationClip)rightMovementAnimation.objectReferenceValue, true, generatedFolder);
            }
            else
            {
                leftMove = CreateFlipClip(leftMove, false, generatedFolder);
                rightMove = CreateFlipClip((AnimationClip)leftMovementAnimation.objectReferenceValue, true, generatedFolder);
            }
        }

        string characterName = Path.GetFileName(sourceFolder).Trim('_').Replace(" ", "_");
        if (string.IsNullOrEmpty(characterName))
            characterName = character.transform.root.name.Replace(" ", "_");
        string assetPath = AssetDatabase.GenerateUniqueAssetPath(
            sourceFolder + "/" + characterName + "_Animator.controller");

        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(assetPath);
        controller.AddParameter("Frente", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Espalda", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("LadoD", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("LadoI", AnimatorControllerParameterType.Trigger);
        controller.AddParameter("Idle", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idleFront = AddState(machine, "_Maga_Idle", frontIdle, new Vector3(700f, 90f));
        AnimatorState idleRight = AddState(machine, "_Maga_ladoDIdle", rightIdle, new Vector3(700f, 220f));
        AnimatorState idleLeft = AddState(machine, "_Maga_ladoLIdle", leftIdle, new Vector3(700f, 350f));
        AnimatorState idleBack = AddState(machine, "_maga_EspaladaIdle", backIdle, new Vector3(700f, 480f));

        AnimatorState moveFront = AddState(machine, "_Maga_frente", frontMove, new Vector3(350f, 90f));
        AnimatorState moveRight = AddState(machine, "_Maga_ladoD", rightMove, new Vector3(350f, 220f));
        AnimatorState moveLeft = AddState(machine, "_Maga_ladoL", leftMove, new Vector3(350f, 350f));
        AnimatorState moveBack = AddState(machine, "_Maga_espalda", backMove, new Vector3(350f, 480f));
        machine.defaultState = idleFront;

        AddDirectionTransition(machine, moveFront, "Frente");
        AddDirectionTransition(machine, moveRight, "LadoD");
        AddDirectionTransition(machine, moveLeft, "LadoI");
        AddDirectionTransition(machine, moveBack, "Espalda");

        AddIdleTransition(moveFront, idleFront);
        AddIdleTransition(moveRight, idleRight);
        AddIdleTransition(moveLeft, idleLeft);
        AddIdleTransition(moveBack, idleBack);

        Animator animator = character.GetComponent<Animator>();
        if (animator == null)
            animator = character.GetComponentInParent<Animator>();
        if (animator == null && !EditorUtility.IsPersistent(character.gameObject))
            animator = Undo.AddComponent<Animator>(character.gameObject);

        if (animator == null)
        {
            AssetDatabase.DeleteAsset(assetPath);
            EditorUtility.DisplayDialog(
                "No se pudo asignar el Animator",
                "Selecciona una instancia del personaje en la escena para poder añadirle el componente Animator.",
                "Aceptar");
            return;
        }

        Undo.RecordObject(animator, "Assign generated character Animator");
        animator.runtimeAnimatorController = controller;
        EditorUtility.SetDirty(animator);
        PrefabUtility.RecordPrefabInstancePropertyModifications(animator);

        SerializedObject characterObject = new SerializedObject(character);
        characterObject.FindProperty("animatorController").objectReferenceValue = controller;
        characterObject.ApplyModifiedProperties();
        EditorUtility.SetDirty(character);
        PrefabUtility.RecordPrefabInstancePropertyModifications(character);

        AssetDatabase.SaveAssets();
        EditorGUIUtility.PingObject(controller);
        EditorUtility.DisplayDialog(
            "Animator creado",
            "Se creó " + Path.GetFileName(assetPath) + " con los cinco triggers y los clips asignados.",
            "Aceptar");
    }

    private static string EnsureGeneratedFolder(AnimationClip source)
    {
        string sourceFolder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(source)).Replace('\\', '/');
        string folder = sourceFolder + "/_OneSideGenerated";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder(sourceFolder, "_OneSideGenerated");
        return folder;
    }

    private static AnimationClip CreateFlipClip(AnimationClip source, bool flipX, string folder)
    {
        string sourceName = Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(source));
        string suffix = flipX ? "_FlipX" : "_NoFlipX";
        string path = folder + "/" + sourceName + suffix + ".anim";
        AnimationClip generated = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (generated == null)
        {
            generated = Object.Instantiate(source);
            generated.name = sourceName + suffix;
            AssetDatabase.CreateAsset(generated, path);
        }
        else
        {
            EditorUtility.CopySerialized(source, generated);
            generated.name = sourceName + suffix;
        }

        EditorCurveBinding binding = EditorCurveBinding.FloatCurve(string.Empty, typeof(SpriteRenderer), "m_FlipX");
        float duration = Mathf.Max(generated.length, 1f / Mathf.Max(1f, generated.frameRate));
        AnimationUtility.SetEditorCurve(generated, binding,
            AnimationCurve.Constant(0f, duration, flipX ? 1f : 0f));
        EditorUtility.SetDirty(generated);
        return generated;
    }

    private static AnimatorState AddState(
        AnimatorStateMachine machine, string stateName, AnimationClip clip, Vector3 position)
    {
        AnimatorState state = machine.AddState(stateName, position);
        state.motion = clip;
        state.speed = MagaStateSpeed;
        return state;
    }

    private static void AddDirectionTransition(
        AnimatorStateMachine machine, AnimatorState destination, string trigger)
    {
        AnimatorStateTransition transition = machine.AddAnyStateTransition(destination);
        transition.AddCondition(AnimatorConditionMode.If, 0f, trigger);
        transition.hasExitTime = false;
        transition.duration = MagaTransitionDuration;
        transition.canTransitionToSelf = true;
    }

    private static void AddIdleTransition(AnimatorState source, AnimatorState destination)
    {
        AnimatorStateTransition transition = source.AddTransition(destination);
        transition.AddCondition(AnimatorConditionMode.If, 0f, "Idle");
        transition.hasExitTime = true;
        transition.exitTime = 0f;
        transition.duration = MagaTransitionDuration;
        transition.canTransitionToSelf = true;
    }
}
