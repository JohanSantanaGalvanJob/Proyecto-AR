using UnityEngine;

public class LoadPlacedObjects : MonoBehaviour {
    private void Start() {
        if (ARGameManager.Instance == null)
            return;

        foreach (PlacedObjectData data in
                 ARGameManager.Instance.placedObjects) {
            Instantiate(
                data.prefab,
                data.position,
                data.rotation
            );
        }
    }
}