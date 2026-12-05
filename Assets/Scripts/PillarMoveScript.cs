using Unity.VisualScripting;
using UnityEngine;

public class PillarMoveScript : MonoBehaviour
{
    [SerializeField] private float moveSpeed;
    [SerializeField] private float deadZone = -15.0f;

    void Update()
    {
        transform.position += Vector3.left * (moveSpeed * Time.deltaTime);
        if (transform.position.x < deadZone)
        {
            Destroy(gameObject);
        }
    }
}    

