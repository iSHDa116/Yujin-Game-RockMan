using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnityChanContoller : MonoBehaviour
{
    
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpForce = 3000.0f;
    [SerializeField] float walkForce = 60.0f;
    [SerializeField] float maxWalkSpeed = 4.0f;

    Rigidbody rigid;
    Animator animator;

    private bool isGrounded=false;


    // Start is called before the first frame update
    void Start()
    {
        
        Application.targetFrameRate = 60;
        this.rigid =  GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded == true )
        {
            animator.SetBool("jump1", true);
            animator.SetBool("wait1", false);
            this.rigid.AddForce(transform.up * this.jumpForce);
        }

        int key = 0;
        if(Input.GetKey(KeyCode.RightArrow)) key = -1;
        if(Input.GetKey(KeyCode.LeftArrow)) key = 1;

        float speedx = Mathf.Abs(this.rigid.velocity.x);

        if(key == 0)
        {
            animator.SetBool("wait1", true);
            animator.SetBool("walk1", false);
        }

        else if(speedx < this.maxWalkSpeed)
        {
            this.rigid.AddForce(transform.right * key * this.walkForce);
            //animator.SetBool("wait1", false);
            animator.SetBool("walk1", true);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("地面"))
        {
            isGrounded = true;
            animator.SetBool("jump1", false);
            animator.SetBool("wait1", true);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("地面"))
        {
            isGrounded = false;
        }
    }
}
