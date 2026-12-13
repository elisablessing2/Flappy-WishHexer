using UnityEngine;

public class TrunkSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float SpawnRate = 3;
    private float timer = 0;
    public float HeighOffset = 8;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < SpawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawnPipe();
            timer = 0;
        }
        
    }

    void SpawnPipe()
    {
        float lowestPoint = transform.position.y - HeighOffset;
        float highestPoint = transform.position.y + HeighOffset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint, highestPoint), 0), transform.rotation);
    }
}
