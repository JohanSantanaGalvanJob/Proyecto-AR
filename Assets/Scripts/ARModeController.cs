using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vuforia;

public class ARModeController : MonoBehaviour {
    public static ARModeController Instance { get; private set; }

    private bool isLoading;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ChangeScene(string sceneName) {
        if (!isLoading) {
            StartCoroutine(SwitchScene(sceneName));
        }
    }

    private IEnumerator SwitchScene(string sceneName) {
        isLoading = true;

        bool useVuforia = sceneName == "Game";

        bool escapeRoom =
            sceneName == "ScapeRoomSettings" ||
            sceneName == "ScapeRoomMenu" ||
            sceneName == "ScapeRoom";

        if (!escapeRoom) {
            GameObject arSystem = GameObject.Find("ARSystem");

            if (arSystem != null) {
                arSystem.SetActive(false);
                Destroy(arSystem);

                yield return null;
            }
        }

        if (!useVuforia) {
            if (VuforiaBehaviour.Instance != null) {
                VuforiaBehaviour.Instance.enabled = false;
            }

            if (VuforiaApplication.Instance.IsInitialized) {
                VuforiaApplication.Instance.Deinit();

                yield return new WaitUntil(() =>
                    !VuforiaApplication.Instance.IsInitialized);
            }

            Debug.Log("[AR] Vuforia desactivado");
        } else {
            if (!VuforiaApplication.Instance.IsInitialized) {
                VuforiaApplication.Instance.Initialize();

                float timeout = Time.realtimeSinceStartup + 15f;

                while (!VuforiaApplication.Instance.IsInitialized &&
                       Time.realtimeSinceStartup < timeout) {
                    yield return null;
                }

                if (!VuforiaApplication.Instance.IsInitialized) {
                    Debug.LogError("[AR] Vuforia no pudo inicializarse");
                    isLoading = false;
                    yield break;
                }
            }

            Debug.Log("[AR] Vuforia inicializado");
        }

        yield return SceneManager.LoadSceneAsync(sceneName);

        isLoading = false;
    }
}