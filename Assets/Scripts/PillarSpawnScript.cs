using UnityEngine;

public class PillarSpawnScript : MonoBehaviour
{
    [SerializeField] private GameObject pillarPrefab;
    [SerializeField] private GameObject spawner;
    [SerializeField] private float timerDelay = 5.0f;

    private float _timer = 0.0f;

    void SpawnPillar()
    {
        
    }

    void Update()
    {
        _timer += Time.deltaTime;
        if (_timer > timerDelay)
            {
            _timer -= timerDelay;
            GameObject pillar = Instantiate(pillarPrefab, spawner.transform.position, Quaternion.identity);
            pillar.transform.position = spawner.transform.position;
            }
    }
}
