using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("目標設定")]
    public Transform target; 

    [Header("跟隨參數")]
    public float smoothSpeed = 0.125f; 
    public Vector3 offset; 
    [Header("視角調整")]
    public bool lookAtTarget = true; 

    void FixedUpdate() 
    {
        if (target == null)
        {
            Debug.LogWarning("CameraController: Target not assigned! Please assign a target in the Inspector.");
            return;
        }

        
        Vector3 desiredPosition = target.position + offset;

        
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        
        transform.position = smoothedPosition;

        
        if (lookAtTarget)
        {
            transform.LookAt(target);
        }
    }
}