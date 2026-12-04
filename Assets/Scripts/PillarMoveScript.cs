using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private GameObject pillars;
    [SerializeField] private float moveSpeed; 
    // Update is called once per frame
    void Update()
    {
        pillars.transform.position += Vector3.left * moveSpeed * Time.deltaTime; 
    }
}
