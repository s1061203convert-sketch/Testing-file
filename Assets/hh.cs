using UnityEngine;

public class MovingCube : MonoBehaviour
{
    
    public Vector3 startPoint;
    public Vector3 endPoint;

    
    public float moveSpeed = 2f;

    private Vector3 targetPosition; 

    void Start()
    {
        
        transform.position = startPoint;
        targetPosition = endPoint;
    }

    void Update()
    {
        
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        
        if (transform.position == targetPosition)
        {
            if (targetPosition == endPoint)
            {
                targetPosition = startPoint; 
            }
            else
            {
                targetPosition = endPoint; 
            }
        }
    }

    
    void OnDrawGizmos()
    {
        if (Application.isPlaying) 
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(targetPosition, 0.2f); 

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(startPoint, endPoint); 
            Gizmos.DrawSphere(startPoint, 0.1f);
            Gizmos.DrawSphere(endPoint, 0.1f);
        }
        else 
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(startPoint, endPoint); 
            Gizmos.DrawSphere(startPoint, 0.1f);
            Gizmos.DrawSphere(endPoint, 0.1f);
        }
    }
}