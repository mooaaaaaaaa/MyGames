using NUnit.Framework;
using System.Collections;
using UnityEngine;

namespace brezel
{
    public class GameManager : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public GameObject[] Enemys;
        public Vector3 spawnValue;
        public int enemyCount;

        public float spawnwait;
        public float startWait;

        public List<GameObject> listEnemys = new List<GameObject>();

        public enum GameStatus
        {
            none,
            play,
            gameOver,
            gameClear,
        }

        public GameStatus gameStatus = GameStatus.none;
       
        void Start()
        {
            gameStatus = gameStatus.play;
            StrartCoroutine(SpawnEnemy());
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        IEnumerator SpawnEnemy()
        {
            yield return new WaitForSeconds(strartWait);
            while (true)
            {
                for(int i = 0; i < enemyCount; i++)
                {
                    GameObject enemy = Enemys[Random.Range(0, Enemys.Length)];
                    Vector3 spawnPosition = new Vector3(Random.Range(-spawnValue.x, spawnValue.x), spawnValue.y, spawnValue.z);
                    Quaternion spawnRotation = Quaternion.identity;
                    listEnemys.Add(Instantiate(enemy, spawnPosition, spawnRotation));
                    yield return new WaitForSeconds(spawnwait);
                }
            }
        }
    }
}
