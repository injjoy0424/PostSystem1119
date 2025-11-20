using UnityEngine;
using Photon.Pun;

public class CameraController : MonoBehaviour
{
    Transform target;

    public float[] CameraPositions;
    public float speed = 5f;

    public void Initialize(Transform T_Object)
    {
        target = T_Object;
    }

    void Update()
    {
        if (target == null)
        {
            return;
        } 

        transform.position = Vector3.Lerp(transform.position,
            new Vector3(target.position.x + CameraPositions[0],
                        target.position.y + CameraPositions[1],
                        target.position.z + CameraPositions[2]), Time.deltaTime * speed);
    }
}
