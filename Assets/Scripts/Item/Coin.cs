using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField]
    float rotateSpeed = 80f;
    [SerializeField]
    int score = 1;
    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(rotateSpeed * Time.deltaTime,0, 0);
    }

    public void GetCoin()
    {
        GameManager.Instance.GetCoin(score);
    }



    
}
