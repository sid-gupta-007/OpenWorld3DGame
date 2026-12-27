using UnityEngine;

public class Main : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Open World 3D Game Initialized!");

        // Instantiate Ground
        GameObject ground = new GameObject("Ground");
        ground.AddComponent<Ground>();

        // Instantiate Camera
        GameObject camera = new GameObject("Camera");
        camera.AddComponent<Camera>();
        camera.AddComponent<CameraController>();
        camera.transform.position = new Vector3(0, 10, -10);
        camera.transform.LookAt(Vector3.zero);
    }
}