using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraFollow : MonoBehaviour
{
    public Transform followTransform;
    public Vector3 offset = new Vector3(0f, 1f, -10f);

    void LateUpdate()
    {
        transform.position = followTransform.position + offset;
        Vector3 targetDirection = (followTransform.position - transform.position);
    }
}
