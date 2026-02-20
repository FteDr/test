using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;

    [Header("예상 사용 코인개수")]
    [SerializeField] private int predictCoinEA;

    [Header("코인프리팹")]
    [SerializeField] private Coin coin;


    public LayerMask coinLayer;

    public Transform ActiveCoinT, InactiveCoinT;

    Queue<Coin> inactiveCoin=new Queue<Coin>();
    
    void Awake()
    {
        //싱글톤
        if (instance != null)
        {
            Destroy(this.gameObject);
            return;
        }
        instance = this;

        //오브젝트풀링 폴더만들기
        GameObject inact = new GameObject("InactiveCoin");
        InactiveCoinT = inact.transform;
        InactiveCoinT.transform.SetParent(this.transform, false);
        GameObject act = new GameObject("ActiveCoin");
        ActiveCoinT = act.transform;
        ActiveCoinT.transform.SetParent(this.transform, false);


        //inactive에 사용할만큼 넣어주기
        for (int i = 0; i < predictCoinEA; i++)
        {
            Coin c = Instantiate(coin);
            c.gameObject.SetActive(false);
            inactiveCoin.Enqueue(c);
        }

        //coinLayer 저장하기
        coinLayer = 1 << coin.gameObject.layer;
    }


    public Coin GetCoin()
    {
        Coin c;
        if (inactiveCoin.Count == 0)
        {
            c = Instantiate(coin, ActiveCoinT);
            c.gameObject.SetActive(true);
            return c;
        }
        else
        {
            c=inactiveCoin.Dequeue();
            c.gameObject.SetActive(true);
            c.transform.SetParent(ActiveCoinT, false);
            return c;
        }
            

            
    }

    public void Release(Coin c)
    {
        if (c.gameObject.activeSelf == false)
            return;
        c.gameObject.SetActive(false);
        c.transform.SetParent(InactiveCoinT, false);
        inactiveCoin.Enqueue(c);
    }





}
