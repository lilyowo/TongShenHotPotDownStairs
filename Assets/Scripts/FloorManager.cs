using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorManager : MonoBehaviour
{
    [SerializeField] GameObject[] floorPrefabs;
    // Start is called before the first frame update
    void Start(){}
    // Update is called once per frame
    void Update(){}

    public void SpawnFloor(){
        int r = Random.Range(0, floorPrefabs.Length);
        GameObject floor = Instantiate(floorPrefabs[r], transform);
        floor.transform.position = new Vector3(Random.Range(-2.6f, 3.49f), -5f, 0f);
    }
}
