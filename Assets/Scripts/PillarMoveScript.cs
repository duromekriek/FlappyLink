using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    public float moveSpeed = 10f;
    
    void FixedUpdate()
    {
       transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

       if (transform.position.x < -10f)
       {
           Destroy(gameObject);
       }
    }
}
