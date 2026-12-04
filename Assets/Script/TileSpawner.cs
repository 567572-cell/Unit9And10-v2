using UnityEngine;


public class TileSpawner : MonoBehaviour
{
    public GameObject[] tilePrefabs;  
    public Transform player;          
    public float tileLength = 30f;   
    public int tilesInFront = 5;      
    public int tilesBehind = 1;       

    float nextTileZ;

    void Start()
    {
        nextTileZ = -tileLength * tilesBehind;

        for (int i = 0; i < tilesInFront + tilesBehind; i++)
        {
            SpawnTile();
        }
    }

    void Update()
    {
        
        if (player.position.z > nextTileZ - tileLength * tilesInFront)
        {
            SpawnTile();
        }
    }

    void SpawnTile()
    {
        int randomNumber = Random.Range(0, tilePrefabs.Length);
        Vector3 position = new Vector3(65f, 1f, nextTileZ);
        Instantiate(tilePrefabs[randomNumber], position, Quaternion.identity);
        nextTileZ = nextTileZ + tileLength;
    }
}
