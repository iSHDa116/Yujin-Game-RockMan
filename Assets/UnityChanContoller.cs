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
        animator.SetBool("wait1", isWaitAnim);
        animator.SetBool("walk1", isWalkAnim);
        animator.SetBool("jump1", isJumpAnim);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            isJumpAnim = true;
            isWalkAnim = false;
            isWaitAnim = false;

            rigid.AddForce(transform.up * jumpForce);
        }

        int key = 0;
        if (Input.GetKey(KeyCode.RightArrow)) key = 1;
        if (Input.GetKey(KeyCode.LeftArrow)) key = -1;

        float speedx = Mathf.Abs(rigid.velocity.x);

        if (key == 0)
        {
            isWaitAnim = true;
            isWalkAnim = false;
        }

        else if (speedx < maxWalkSpeed)
        {
            isWalkAnim = true;
            isWaitAnim = false;

            rigid.velocity = new Vector3(0, rigid.velocity.y, walkForce * key);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("地面"))
        {
            isGrounded = true;
            isJumpAnim = false;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("地面"))
        {
            isGrounded = false;
            isJumpAnim = true;
        }
    }

    void UpdateAnimation()
    {
        animator.SetBool("wait1", state == PlayerState.Wait);
        animator.SetBool("walk1", state == PlayerState.Walk);
        animator.SetBool("jump1", state == PlayerState.Jump);
    }
    
}
