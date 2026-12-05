using System;
using UnityEngine;

public class TriggerScoreScript : MonoBehaviour
{
    private ScoreScript _scoreScript;
    void Start()
    {
        _scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }

    private void OnTriggerEnter2D(Collider2D colliderInfo)
    {
        _scoreScript.AddScore();
    }
}
