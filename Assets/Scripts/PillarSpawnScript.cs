using System;
using UnityEngine;
using Random = UnityEngine.Random;


public class PillarSpawnScript : MonoBehaviour
{
    private float timer = 2.0f;
    [SerializeField] private GameObject pillar;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    private void SpawnPillar()
    {
        Instantiate(pillar, new Vector3(10f , Random.Range(-2.8f, 2.8f) , 0f), Quaternion.identity);
    }
    
    // Update is called once per frame
    void FixedUpdate()
    {
        timer -= Time.deltaTime;
        
            if (timer <= 0f )
            {
                timer = 2f;
                SpawnPillar();
                Debug.Log($"{timer} is good");
            }
    }
}
