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

    private bool isGrounded = false;

    private bool isWaitAnim = false;
    private bool isWalkAnim = false;
    private bool isJumpAnim = false;
    enum PlayerState { Wait, Walk, Jump }
    PlayerState state = PlayerState.Wait;



    // Start is called before the first frame update
    void Start()
    {

        Application.targetFrameRate = 60;
        this.rigid = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        float speedx = Mathf.Abs(rigid.velocity.z);

        if (key == 0 && isGrounded)
        {
            rigid.velocity = new Vector3(0, rigid.velocity.y, 0);

            transform.eulerAngles = new Vector3(0, 90, 0);
            animator.SetBool("wait1", true);
            animator.SetBool("walk1", false);

        }
        else if (speedx < maxWalkSpeed && isGrounded)
        {
            animator.SetBool("wait1", false);
            animator.SetBool("walk1", true);

            if(key > 0)
            {
                transform.eulerAngles = new Vector3(0, 0, 0);
            }
            else
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
            }

            rigid.velocity = new Vector3(0, rigid.velocity.y, walkForce * key);
        }
        else
        {
            
        }

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            animator.SetBool("wait1", false);
            animator.SetBool("walk1", false);
            animator.SetBool("jump1", true);
            rigid.AddForce(transform.up * jumpForce);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Grounded"))
        {
            isGrounded = true;
            animator.SetBool("jump1", false);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Grounded"))
        {
            isGrounded = false;

        }
    }
}
