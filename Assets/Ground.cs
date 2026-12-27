using UnityEngine;

public class Ground : MonoBehaviour
{
    void Start()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.transform.position = new Vector3(0, 0, 0);
        ground.transform.localScale = new Vector3(10, 1, 10);
    }
}