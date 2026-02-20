using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMove : MonoBehaviour
{
    [Header("회전 및 이동속도")]
    [SerializeField] float rotateSpeed = 20f;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 10f;

    [SerializeField] LayerMask floorLayerMask;

    Rigidbody rb;
    bool jumpCk = false;
    private void Awake()
    {
        rb=GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }

    void Update()
    {
        MoveKey();
    }

    void MoveKey()
    {
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(0, -rotateSpeed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(0, rotateSpeed * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.position -= transform.forward * moveSpeed * Time.deltaTime;
        }
        if (jumpCk == false && Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(transform.up * jumpForce,ForceMode.Impulse);
            jumpCk = true;
            print("점프");

        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if(((1<<collision.gameObject.layer) & floorLayerMask) !=0)
        {
            jumpCk = false;
        }
    }
}
