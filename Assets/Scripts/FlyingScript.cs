using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    [SerializeField] private int flyingSpeed = 0;
    [SerializeField] private Rigidbody2D rb;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
            {
            rb.linearVelocity = Vector2.up * flyingSpeed;
            }
    }
}
