using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [SerializeField] float objectiveCoin=10;
    [SerializeField] float fieldCoinLimit=5;

    [SerializeField] Transform SpawnPos;
    [SerializeField] float SpawnRange = 5f;
    int playerCoin = 0;

    void Start()
    {
        if (Instance != null)
            Destroy(this.gameObject);
        Instance = this;
    }
    private void Update()
    {
        
        ClearCk();
        CoinCreate();
    }

    private void CoinCreate()
    {
        if (CoinManager.instance.ActiveCoinT.childCount < fieldCoinLimit)
        {
            Coin c = CoinManager.instance.GetCoin();
            c.transform.position = GetCoinSpawnPos();
        }
    }
    Vector3 GetCoinSpawnPos()
    {

        float x = Random.Range(-SpawnRange,SpawnRange);
        float z = Random.Range(-SpawnRange, SpawnRange);

        Vector3 rangePos = SpawnPos.transform.position+new Vector3(x, 0.77f, z);
        return rangePos;
    }

    private void ClearCk()
    {
        if (playerCoin >= objectiveCoin)
        {
            SceneManager.LoadScene(1);
        }
    }
    public void GetCoin(int score)
    {
        playerCoin += score;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 30;

        GUI.Label(new Rect(10, 10, 100, 50), $"Score:{playerCoin}/{objectiveCoin}",style);
    }
}
