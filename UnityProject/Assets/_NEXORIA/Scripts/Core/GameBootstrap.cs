using UnityEngine;
using UnityEngine.SceneManagement;

namespace Nexoria.Core
{
    /// <summary>
    /// Attach this component to a GameObject in the Bootstrap scene.
    /// It opens the first playable scene when the app starts.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private string firstSceneName = "Aurelis_District_1_Graybox";

        private void Start()
        {
            if (string.IsNullOrWhiteSpace(firstSceneName))
            {
                Debug.LogError("[NEXORIA] Set the first scene name in GameBootstrap.");
                enabled = false;
                return;
            }

            if (SceneManager.GetActiveScene().name == firstSceneName)
            {
                return;
            }

            SceneFlow.Load(firstSceneName);
        }
    }
}
