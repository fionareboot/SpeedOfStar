using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Terrain : MonoBehaviour
{
    float maxSize;

    public List<Transform> terrain = new List<Transform>();

    private void Awake()
    {
        maxSize = Camera.main.orthographicSize * 2;
    }

    void Update()
    {
        this.transform.position += Vector3.down * 3 * Time.deltaTime;
        TerrainChecker();
    }

    void TerrainChecker()
    {
        Scene nameIs = SceneManager.GetActiveScene();

        for(int i = 0; i <= 2; i++)
        {
            if(terrain[i].position.y < -maxSize)
            {
                if(nameIs.name == "GameLobby")
                {
                    terrain[i].position = new Vector3(0, 20, 0);
                }
                if(nameIs.name != "GameLobby")
                {
                    terrain[i].position = new Vector3(0, 18, 0);
                }
            }
        }

    }
}
