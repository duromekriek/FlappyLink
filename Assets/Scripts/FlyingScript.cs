using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    public float MaximumVerticalSpeed = 1000f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    
    
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rb.linearVelocity = new Vector2(0f, MaximumVerticalSpeed) * Time.deltaTime;
        }
    }
}
