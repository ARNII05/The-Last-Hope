using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; 
    public float smoothSpeed = 0.125f;
    public Vector3 offset = new Vector3(0, 3, -10);
    public float minX, maxX; 

    private void LateUpdate()
    {
        if (target == null) return; 

        float targetX = Mathf.Clamp(target.position.x + offset.x, minX, maxX);
        Vector3 desiredPosition = new Vector3(targetX, transform.position.y, transform.position.z);

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
    }
}