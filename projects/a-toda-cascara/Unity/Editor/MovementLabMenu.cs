using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ATodaCascara.MovementSample
{
    public static class MovementLabMenu
    {
        private const string Menu = "Tools/A Toda Cáscara/";

        [MenuItem(Menu + "New movement lab")]
        private static void CreateScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0f, 1f, -10f);
            Undo.RegisterCreatedObjectUndo(camera, "Add lab camera");
            var lab = new GameObject("Movement lab", typeof(MovementLab));
            Undo.RegisterCreatedObjectUndo(lab, "Add movement lab");
            EditorSceneManager.MarkSceneDirty(scene);
        }

        [MenuItem(Menu + "Run speed checks")]
        private static void CheckSpeed()
        {
            Check("run acceleration", 0f, 1f, false, 1.1f);
            Check("roll acceleration", 8f, 1f, true, 9f);
            Check("run cap", 7.8f, 1f, false, 8f);
            Check("roll cap", 13.8f, 1f, true, 14f);
            Check("roll left", -13.8f, -1f, true, -14f);
            Check("coast with Shift", 8f, 0f, true, 7.84f);
            Check("normal braking", 8f, 0f, false, 6.9f);
            Check("stop without overshoot", 0.04f, 0f, true, 0f);
            Debug.Log("A Toda Cáscara: all eight speed checks passed.");
        }

        private static void Check(string label, float current, float axis, bool held, float expected)
        {
            float actual = EggMotor.NextSpeed(current, axis, held, 0.02f);
            if (!Mathf.Approximately(expected, actual))
                throw new InvalidOperationException($"{label}: expected {expected}, got {actual}.");
        }
    }
}
