using UnityEngine;

using System.Collections.Generic;
using UnityEngine;

public class ARGameManager : MonoBehaviour {
    public static ARGameManager Instance { get; private set; }

    public List<PlacedObjectData> placedObjects =
        new List<PlacedObjectData>();

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddObject(GameObject prefab,
                          Vector3 position,
                          Quaternion rotation) {
        placedObjects.Add(
            new PlacedObjectData(prefab, position, rotation)
        );
    }

    public void ClearObjects() {
        placedObjects.Clear();
    }
}
