using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnManager : MonoBehaviour
{
    public Transform[] spawn_Point;
    public List<GameObject> monster;
    Scene scene_Manager;

    private void Start()
    {
        scene_Manager = SceneManager.GetActiveScene();
        Spawn();
    }

    void Spawn()
    {
        if (scene_Manager.name == "MainGameScene")
        {
            // 1-1
            StartCoroutine(SpawnPoint1(5, 0, 0, 1, 0f, "Down")); // 1

            StartCoroutine(SpawnPoint2(5, 0, 1, 1, 5f, 2, "Down")); // 2

            StartCoroutine(SpawnPoint3(5, 0, 3, 1, 15f, 4, "Right", "Left")); // 3

            // 1-2

            StartCoroutine(SpawnPoint1(5, 1, 5, 1, 20f, "Left")); // 4 

            StartCoroutine(SpawnPoint1(5, 1, 6, 1, 25f, "Left")); // 5

            StartCoroutine(SpawnPoint3(5, 0, 7, 1, 30f, 8, "Left", "Right")); // 6

            // 1-3

            StartCoroutine(SpawnPoint3(5, 0, 9, 1, 35f, 10, "Right", "Left"));

            StartCoroutine(SpawnPoint1(5, 1, 11, 1, 40f, "Left"));

            StartCoroutine(SpawnPoint1(5, 1, 12, 1, 45f, "Left"));
        }

        if (scene_Manager.name == "MainGameStage2")
        {
            // 2-1

            StartCoroutine(SpawnPoint1(5, 2, 0, 1, 0f, "Right"));

            StartCoroutine(SpawnPoint3(5, 0, 1, 1, 5f, 2, "Right", "Left"));

            StartCoroutine(SpawnPoint2(5, 2, 3, 1, 10f, 4, "Right"));

            // 2-2

            StartCoroutine(SpawnPoint3(5, 0, 5, 1, 15f, 6, "Right", "Left"));

            StartCoroutine(SpawnPoint4(5, 3, 7, 1, 25f, 8, 9, "Right", "Right", "Right"));

            StartCoroutine(SpawnPoint3(5, 1, 10, 1, 30f, 11, "Right", "Left"));

            // 2-3

            StartCoroutine(SpawnPoint3(5, 0, 12, 1, 40f, 13, "Right", "Left"));

            StartCoroutine(SpawnPoint5(5, 0, 3, 14, 1, 50f, 15, 16, 17, 18, "Down", "Right"));

            StartCoroutine(SpawnPoint6(5, 0, 1, 2, 3, 1, 60f, 19, 20, 21, 22, "R_D_Diagonal", "L_D_Diagonal", "R_U_Diagonal", "L_U_Diagonal"));

            StartCoroutine(BossSpawnPoint(4,24,1,60f));
        }
    }
    IEnumerator SpawnPoint1(int count, int mon_type, int pos, float spawn_Delay, float pattern_Delay, string dir)
    {
        yield return new WaitForSeconds(pattern_Delay);
        for (int i = 0; i < count; i++)
        {
            GameObject mon_Prefabs = Instantiate(monster[mon_type], spawn_Point[pos].position, spawn_Point[pos].rotation);
            mon_Prefabs.name = dir;
            yield return new WaitForSeconds(spawn_Delay);
        }

    }
    IEnumerator SpawnPoint2(int count, int mon_type, int pos, float spawn_Delay, float pattern_Delay, int pos2, string dir)
    {
        yield return new WaitForSeconds(pattern_Delay);
        for (int i = 0; i < count; i++)
        {
            GameObject mon_Prefabs1 = Instantiate(monster[mon_type], spawn_Point[pos].position, spawn_Point[pos].rotation);
            GameObject mon_Prefabs2 = Instantiate(monster[mon_type], spawn_Point[pos2].position, spawn_Point[pos2].rotation);
            mon_Prefabs1.name = dir;
            mon_Prefabs2.name = dir;
            yield return new WaitForSeconds(spawn_Delay);
        }
    }

    IEnumerator SpawnPoint3(int count, int mon_type, int pos, float spawn_Delay, float pattern_Delay, int pos2, string dir1, string dir2)
    {
        yield return new WaitForSeconds(pattern_Delay);
        for (int i = 0; i < count; i++)
        {
            GameObject mon_Prefabs1 = Instantiate(monster[mon_type], spawn_Point[pos].position, spawn_Point[pos].rotation);
            GameObject mon_Prefabs2 = Instantiate(monster[mon_type], spawn_Point[pos2].position, spawn_Point[pos2].rotation);
            mon_Prefabs1.name = dir1;
            mon_Prefabs2.name = dir2;
            yield return new WaitForSeconds(spawn_Delay);
        }
    }

    IEnumerator SpawnPoint4(int count, int mon_type, int pos, float spawn_Delay, float pattern_Delay, int pos2, int pos3, string dir1, string dir2, string dir3)
    {
        yield return new WaitForSeconds(pattern_Delay);
        for (int i = 0; i < count; i++)
        {
            GameObject mon_Prefabs1 = Instantiate(monster[mon_type], spawn_Point[pos].position, spawn_Point[pos].rotation);
            GameObject mon_Prefabs2 = Instantiate(monster[mon_type], spawn_Point[pos2].position, spawn_Point[pos2].rotation);
            GameObject mon_Prefabs3 = Instantiate(monster[mon_type], spawn_Point[pos3].position, spawn_Point[pos3].rotation);
            mon_Prefabs1.name = dir1;
            mon_Prefabs2.name = dir2;
            mon_Prefabs3.name = dir3;
            yield return new WaitForSeconds(spawn_Delay);
        }
    }

    IEnumerator SpawnPoint5(int count, int mon_type, int mon_type2, int pos, float spawn_Delay, float pattern_Delay, int pos2, int pos3, int pos4, int pos5, string dir1, string dir2)
    {
        yield return new WaitForSeconds(pattern_Delay);
        for (int i = 0; i < count; i++)
        {
            GameObject mon_Prefabs1 = Instantiate(monster[mon_type], spawn_Point[pos].position, spawn_Point[pos].rotation);
            GameObject mon_Prefabs2 = Instantiate(monster[mon_type], spawn_Point[pos2].position, spawn_Point[pos2].rotation);
            GameObject mon_Prefabs3 = Instantiate(monster[mon_type2], spawn_Point[pos3].position, spawn_Point[pos3].rotation);
            GameObject mon_Prefabs4 = Instantiate(monster[mon_type2], spawn_Point[pos4].position, spawn_Point[pos4].rotation);
            GameObject mon_Prefabs5 = Instantiate(monster[mon_type2], spawn_Point[pos5].position, spawn_Point[pos5].rotation);
            mon_Prefabs1.name = dir1;
            mon_Prefabs2.name = dir1;
            mon_Prefabs3.name = dir2;
            mon_Prefabs4.name = dir2;
            mon_Prefabs5.name = dir2;

            yield return new WaitForSeconds(spawn_Delay);
        }
    }

    IEnumerator SpawnPoint6(int count, int mon_type, int mon_type2, int mon_type3, int mon_type4,
        float spawn_Delay, float pattern_Delay, int pos1, int pos2, int pos3, int pos4, string dir1, string dir2, string dir3, string dir4)
    {
        yield return new WaitForSeconds(pattern_Delay);
        for (int i = 0; i < count; i++)
        {
            GameObject mon_Prefabs1 = Instantiate(monster[mon_type], spawn_Point[pos1].position, spawn_Point[pos1].rotation);
            GameObject mon_Prefabs2 = Instantiate(monster[mon_type2], spawn_Point[pos2].position, spawn_Point[pos2].rotation);
            GameObject mon_Prefabs3 = Instantiate(monster[mon_type3], spawn_Point[pos3].position, spawn_Point[pos3].rotation);
            GameObject mon_Prefabs4 = Instantiate(monster[mon_type4], spawn_Point[pos4].position, spawn_Point[pos4].rotation);
          
            mon_Prefabs1.name = dir1;
            mon_Prefabs2.name = dir2;
            mon_Prefabs3.name = dir3;
            mon_Prefabs4.name = dir4;

            yield return new WaitForSeconds(spawn_Delay);
        }
    }

    IEnumerator BossSpawnPoint(int mon_type, int pos, float spawn_Delay, float pattern_Delay)
    {
        yield return new WaitForSeconds(pattern_Delay);
        GameObject mon_Prefabs = Instantiate(monster[mon_type], spawn_Point[pos].position, spawn_Point[pos].rotation);
        
        GameObject temp = GameObject.Find("GameManager");
        GameManager manager = temp.GetComponent<GameManager>();
        mon_Prefabs.name = "MainBoss";
        manager.isBossSpawn = true;
    }
}
