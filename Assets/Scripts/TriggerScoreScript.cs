using UnityEngine;

public class TriggerScoreScript : MonoBehaviour
{
    private ScoreScript scoreScript;
    
    void Start()
    {
        scoreScript = GameObject.FindAnyObjectByType<ScoreScript>();
    }
    
    private void OnTriggerEnter2D(Collider2D colliderInfo)
    {
        scoreScript.AddScore();
    }
}
