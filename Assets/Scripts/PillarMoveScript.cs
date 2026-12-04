using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    public float moveSpeed = 10f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
       transform.position += Vector3.left * (moveSpeed * Time.deltaTime);

       if (transform.position.x < -10f)
       {
           Destroy(gameObject);
       }
    }
}
