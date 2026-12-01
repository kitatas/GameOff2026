using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine;

namespace GameOff2026.Editor
{
    public static class BootScenePlayer
    {
        [MainToolbarElement(
                "Custom/" + nameof(BootScenePlayer),
                defaultDockPosition = MainToolbarDockPosition.Middle),
        ]
        public static MainToolbarElement CreatePlaySceneZeroButton()
        {
            var icon = EditorGUIUtility.IconContent("PlayButton").image as Texture2D;
            var content = new MainToolbarContent(icon, "Play Boot Scene");
            return new MainToolbarButton(content, OnClick);
        }

        private static void OnClick()
        {
            if (EditorBuildSettings.scenes.Length == 0)
            {
                EditorUtility.DisplayDialog("Error", "Not found Build Settings scenes.", "OK");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            var scene0Path = EditorBuildSettings.scenes[0].path;
            var scene0Asset = AssetDatabase.LoadAssetAtPath<SceneAsset>(scene0Path);
            if (scene0Asset == null)
            {
                EditorUtility.DisplayDialog("Error", "Failed to load Scene 0.", "OK");
                return;
            }

            EditorSceneManager.playModeStartScene = scene0Asset;
            EditorApplication.isPlaying = true;
            EditorApplication.playModeStateChanged += ResetPlayModeStartScene;
        }

        private static void ResetPlayModeStartScene(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                EditorSceneManager.playModeStartScene = null;
                EditorApplication.playModeStateChanged -= ResetPlayModeStartScene;
            }
        }
    }
}