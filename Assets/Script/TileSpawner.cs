using UnityEngine;

// Keeps making new ground tiles in front of the player so the run never ends.
// Put this on an empty object called "TileSpawner".
public class TileSpawner : MonoBehaviour
{
    public GameObject[] tilePrefabs;  // drag your tile prefabs in here (one or more)
    public Transform player;          // drag the Player here
    public float tileLength = 30f;    // how long one tile is
    public int tilesInFront = 5;      // how many tiles to keep ahead of the player
    public int tilesBehind = 1;       // how many tiles to put behind the player at the start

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
        // When the player gets close to the last tile, add another one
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
