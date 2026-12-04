using UnityEngine;

public class ScoreScript : MonoBehaviour
{
    private GameObject pillar;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameObject.FindAnyObjectByType<ScoreScript>();
    }
}
