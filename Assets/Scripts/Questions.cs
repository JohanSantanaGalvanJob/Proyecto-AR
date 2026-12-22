using System;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using Random = UnityEngine.Random;

public class Questions : MonoBehaviour
{

    public GameObject panel;
    public Camera arCamera;

    [SerializeField]
    string[] respuestas, preguntas;


    void Start() {
        panel.SetActive(false);
    }

    void Update() {
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began) {
            DetectarToque(Input.GetTouch(0).position);
        }

        if (Input.GetMouseButtonDown(0)) {
            DetectarToque(Input.mousePosition);
        }
    }







    void DetectarToque(Vector2 posicion) {
        Ray ray = arCamera.ScreenPointToRay(posicion);

        if (Physics.Raycast(ray, out RaycastHit hit)) {
            panel.SetActive(true);
            int num = Random.Range(0, 2);
            if (num == 1) {
                
            } else {

            }
        }
        panel.SetActive(false);
    }
}
