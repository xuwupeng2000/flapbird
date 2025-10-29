using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawScript : MonoBehaviour
{

    public GameObject pipePrefab;
    public float spawnRate = 10f;
    public float highOffset = 10f;
    private float timer = 0f;
    // Start is called before the first frame update
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {

        if (timer > spawnRate)
        {
            SpawnPipe();
            timer = 0f;
        }
        else
        {
            timer += Time.deltaTime;
        }

    }

    void SpawnPipe()
    {
        float highest = transform.position.y + highOffset;
        float lowest = transform.position.y - highOffset;
        Instantiate(pipePrefab, new Vector3(transform.position.x, Random.Range(lowest, highest), 0), transform.rotation);
    }
}
