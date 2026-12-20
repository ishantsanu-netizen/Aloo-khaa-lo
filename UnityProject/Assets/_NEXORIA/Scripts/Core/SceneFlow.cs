using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nexoria.Core
{
    /// <summary>
    /// Small scene-loading utility for the initial NEXORIA project shell.
    /// Scenes must be included in the project's Build Settings / Build Profiles.
    /// </summary>
    public static class SceneFlow
    {
        private static bool isLoading;

        public static bool IsLoading => isLoading;

        public static bool Load(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("[NEXORIA] Scene name is empty.");
                return false;
            }

            if (isLoading)
            {
                Debug.LogWarning("[NEXORIA] A scene transition is already in progress.");
                return false;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError(
                    $"[NEXORIA] Scene '{sceneName}' is not available in the build scene list."
                );
                return false;
            }

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

            if (operation == null)
            {
                Debug.LogError($"[NEXORIA] Could not start loading scene '{sceneName}'.");
                return false;
            }

            isLoading = true;
            operation.completed += _ => isLoading = false;
            return true;
        }
    }
}
