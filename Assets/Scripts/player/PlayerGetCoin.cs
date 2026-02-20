using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGetCoin : MonoBehaviour
{
    
    void Start()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        // 코인에 충돌시
        if ((1 << other.gameObject.layer & CoinManager.instance.coinLayer) != 0)
        {
            Coin c = other.gameObject.GetComponent<Coin>();
            c.GetCoin();
            CoinManager.instance.Release(c);
        }

    }
}
