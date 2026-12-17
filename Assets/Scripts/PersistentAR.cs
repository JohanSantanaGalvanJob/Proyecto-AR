using UnityEngine;

public class PersistentAR : MonoBehaviour {
    private static PersistentAR instance;

    private void Awake() {
        if (instance != null && instance != this) {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}