using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    [SerializeField] private GameObject pillarPrefab;
    [SerializeField] private GameObject spawner;
    [SerializeField] private float timerDelay = 5.0f;
    [SerializeField] private float spawnOffset = 3.0f;
    private float _timer = 0.0f;

    void SpawnPillar()
    {
        float highestValue = transform.position.y + spawnOffset;
        float lowestValue = transform.position.y - spawnOffset;
        Vector3 pillarPosition = new Vector3(transform.position.x, Random.Range(lowestValue, highestValue), 0.0f);
        Instantiate(pillarPrefab, pillarPosition, transform.rotation);
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > timerDelay)
            {
                SpawnPillar();
                _timer -= timerDelay;
                print("Reset"); 
            }
    }
}
