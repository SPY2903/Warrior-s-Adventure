using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float dashForce = 4f;
    [SerializeField] private float anchorJumpForce = 10f;
    [SerializeField] private float dashingTime = 0.2f;
    [SerializeField] private float slideForce = 4f;
    [SerializeField] private float slidingTime = 0.2f;
    [SerializeField] private float attackDelay = 1.2f;
    [SerializeField] private LayerMask jumpAbleGround, pointAbleAnchor;
    [SerializeField] private GameObject anchorArm;
    private Rigidbody2D rb;
    private Animator anim;
    private BoxCollider2D coll, anchorArmColl;
    private int currentHealth;
    private float dirX, dirY, gravityScale, originalBoxcolliderSizeY, crouchBoxcolliderSizeY = 1.14f,
    originalBoxColliderOffsetY, crouchBoxColliderOffsetY = -0.26f, slideBoxColliderSizeY = 0.9f,
    slideBoxColliderOffsetY = -0.37f;
    private bool isAlive = true, facingRight = true, isJump = false, canDash = true, isDashing = false,
    isCrouching = false,isAttack = false,isAttacking = false, isWall = false;
    private string currentState;
    private enum movementState { ide, run, fall, crouch, climbingLadder, stopClimbLadder };
    public bool ClimbingAllowed { get; set; }

    const string PLAYER_IDE = "Idle";
    const string PLAYER_RUN = "Run";
    const string PLAYER_JUMP = "jump";
    const string PLAYER_FALL = "Fall";
    const string PLAYER_CROUCH = "Croush";
    const string PLAYER_CROUCHING = "Crouching";
    const string PLAYER_DASH = "Dash";
    const string PLAYER_DASH_ATTACH = "Dash-Attack";
    const string PLAYER_ATTACK = "Attack";
    const string PLAYER_HURT = "Hurt";
    const string PLAYER_DEATH = "Death";
    const string PLAYER_LADDER = "Ladder";
    const string PLAYER_STOP_CLIMB = "StopClimb";
    const string PLAYER_SLIDE = "Slide";
    const string PLAYER_EDGE_IDLE = "Edge-Idle";
    const string PLAYER_EDGE_GRAB = "Edge-Grab";
    const string PLAYER_WALL_SLIDE = "Wall-Slide";
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coll = GetComponent<BoxCollider2D>();
        anchorArmColl = anchorArm.GetComponent<BoxCollider2D>();
        currentHealth = maxHealth;
        gravityScale = rb.gravityScale;
        originalBoxcolliderSizeY = coll.size.y;
        originalBoxColliderOffsetY = coll.offset.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDashing)
        {
            if (Input.GetKeyDown(KeyCode.C))
            {
                //anim.SetTrigger("isDashAttack");
                ChangeAnimationState(PLAYER_DASH_ATTACH);
                isDashing = false;
            }
            return;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isJump = true;
        }
        if(dirY < 0)
        {
            isCrouching = true;
        }
        if(dirY == 0)
        {
            isCrouching = false;
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            isAttack = true;
        }


        if (Input.GetKeyDown(KeyCode.Z) && canDash && !isCrouching)
        {
            if (!facingRight)
            {
                rb.velocity = new Vector2(-dashForce * transform.localScale.x, transform.position.y);
            }
            else
            {
                rb.velocity = new Vector2(dashForce * transform.localScale.x, transform.position.y);
            }
            StartCoroutine(Dash(dashingTime));
        }
        //if (Input.GetKeyDown(KeyCode.LeftShift) && IsGrounded() && canDash)
        //{
        //    //anim.SetTrigger("isSlide");
        //    ChangeAnimationState(PLAYER_SLIDE);
        //    coll.size = new Vector2(coll.size.x, slideBoxColliderSizeY);
        //    coll.offset = new Vector2(coll.offset.x, slideBoxColliderOffsetY);
        //    if (!facingRight)
        //    {
        //        rb.velocity = new Vector2(-slideForce * transform.localScale.x, transform.position.y);
        //    }
        //    else
        //    {
        //        rb.velocity = new Vector2(slideForce * transform.localScale.x, transform.position.y);
        //    }
        //    StartCoroutine(Dash(slidingTime));
        //}
        //if (Input.GetKeyDown(KeyCode.Space) && !ClimbingAllowed && IsAnchor() && !IsGrounded())
        //{
        //    ChangeAnimationState(PLAYER_JUMP);
        //    //anim.SetTrigger("isJump");
        //    rb.velocity = new Vector2(rb.velocity.x, anchorJumpForce);
        //}
        //if (Input.GetKeyDown(KeyCode.Space) && isWall && !IsAnchor() && !IsGrounded())
        //{
        //    ChangeAnimationState(PLAYER_EDGE_GRAB);
        //    //anim.SetTrigger("isEdgeGrab");
        //    rb.velocity = new Vector2(rb.velocity.x, jumpForce);

        //}
        //if (!isCrouching && IsGrounded() && dirX != 0)
        //{
        //    ChangeAnimationState(PLAYER_RUN);
        //    //anim.ResetTrigger("isCrouch");
        //    //anim.SetInteger("state", (int)movementState.run);
        //}
        //if (dirY < 0 && IsGrounded())
        //{
        //    isCrouching = true;
        //    coll.size = new Vector2(coll.size.x, crouchBoxcolliderSizeY);
        //    coll.offset = new Vector2(coll.offset.x, crouchBoxColliderOffsetY);
        //    ChangeAnimationState(PLAYER_CROUCH);
        //    //anim.SetTrigger("isCrouch");
        //}
        //if (rb.velocity.y < 0f && !IsGrounded() && !ClimbingAllowed)
        //{
        //    ChangeAnimationState(PLAYER_FALL);
        //    //anim.ResetTrigger("isEdgeGrab");
        //    //anim.SetInteger("state", (int)movementState.fall);
        //}
        //if (ClimbingAllowed && dirY != 0 && !IsGrounded())
        //{
        //    ChangeAnimationState(PLAYER_LADDER);
        //    //anim.ResetTrigger("isCrouch");
        //    //anim.SetInteger("state", (int)movementState.climbingLadder);
        //}
        //if (ClimbingAllowed && dirY == 0 && !IsGrounded())
        //{
        //    ChangeAnimationState(PLAYER_STOP_CLIMB);
        //    //anim.SetInteger("state", (int)movementState.stopClimbLadder);
        //}
        //if (isWall && !IsGrounded() && !IsAnchor())
        //{
        //    ChangeAnimationState(PLAYER_WALL_SLIDE);
        //    //anim.SetTrigger("isWallSlide");
        //    //anim.SetInteger("state", 20);
        //}
        //if (IsAnchor() && !Input.GetKeyDown(KeyCode.Space) && !IsGrounded())
        //{
        //    ChangeAnimationState(PLAYER_EDGE_IDLE);
        //    //anim.SetTrigger("isEdgeIde");
        //}
        //if (IsGrounded() && dirX == 0 && dirY == 0 && !isCrouching)
        //{
        //    //anim.ResetTrigger("isWallSlide");
        //    //anim.ResetTrigger("isCrouch");
        //    isCrouching = false;
        //    if (!isDashing)
        //    {
        //        coll.size = new Vector2(coll.size.x, originalBoxcolliderSizeY);
        //        coll.offset = new Vector2(coll.offset.x, originalBoxColliderOffsetY);
        //    }
        //    ChangeAnimationState(PLAYER_IDE);
        //    //anim.SetInteger("state", (int)movementState.ide);
        //}
    }

    private void FixedUpdate()
    {
        if (isAlive)
        {
            if (isDashing)
            {
                if (Input.GetKeyDown(KeyCode.C))
                {
                    //anim.SetTrigger("isDashAttack");
                    ChangeAnimationState(PLAYER_DASH_ATTACH);
                    isDashing = false;
                }
                return;
            }
            dirX = Input.GetAxis("Horizontal");
            dirY = Input.GetAxis("Vertical");
            if (dirX > 0)
            {
                if (!facingRight)
                {
                    Flip();
                }
            }
            else if (dirX < 0)
            {
                if (facingRight)
                {
                    Flip();
                }
            }
            if (!isCrouching && dirX != 0 && !isAttacking)
            {
                rb.velocity = new Vector2(dirX * speed, rb.velocity.y);
            }
            if (IsGrounded() && !isAttacking)
            {
                if (dirX != 0 && !isCrouching)
                {
                    anim.Play(PLAYER_RUN);
                }
                else
                {
                    if (!isDashing)
                    {
                        coll.size = new Vector2(coll.size.x, originalBoxcolliderSizeY);
                        coll.offset = new Vector2(coll.offset.x, originalBoxColliderOffsetY);
                    }
                    if (!isCrouching && !isDashing )
                    {
                        anim.Play(PLAYER_IDE);
                    }
                }
                if (isJump)
                {
                    isJump = false;
                    rb.velocity = new Vector2(0, jumpForce);
                    anim.Play(PLAYER_JUMP);
                }
                if (isCrouching)
                {
                    coll.size = new Vector2(coll.size.x, crouchBoxcolliderSizeY);
                    coll.offset = new Vector2(coll.offset.x, crouchBoxColliderOffsetY);
                    anim.Play(PLAYER_CROUCHING);
                }
            }
            if (rb.velocity.y < 0f && !IsGrounded() && !ClimbingAllowed)
            {
                anim.Play(PLAYER_FALL);
            }
            if (isAttack && rb.velocity.y == 0f)
            {
                isAttack = false;
                if (!isAttacking)
                {
                    isAttacking = true;
                    anim.Play(PLAYER_ATTACK);
                    Invoke("AttackComplete", attackDelay);
                }
            }
            
            //if (ClimbingAllowed)
            //{
            //    rb.gravityScale = 0;
            //    rb.velocity = new Vector2(rb.velocity.x, dirY * speed);
            //}
            //if (!ClimbingAllowed)
            //{
            //    rb.gravityScale = gravityScale;
            //}

        }
    }

    void ChangeAnimationState(string newState)
    {
        if (currentState == newState) return;
        anim.Play(newState);
        currentState = newState;
    }

    void Flip()
    {
        facingRight = !facingRight;
        transform.Rotate(0, 180, 0);
    }

    void AttackComplete()
    {
        isAttacking = false;
    }

    bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, .1f, jumpAbleGround);
    }

    bool IsAnchor()
    {
        return Physics2D.BoxCast(anchorArmColl.bounds.center, anchorArmColl.bounds.size, 0f, Vector2.down, .1f, pointAbleAnchor);
    }

    IEnumerator Dash(float time)
    {
        canDash = false;
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        ChangeAnimationState(PLAYER_DASH);
        yield return new WaitForSeconds(time);
        rb.gravityScale = originalGravity;
        isDashing = false;
        canDash = true;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Spike"))
        {
            TakeDame(20);
            if (currentHealth == 0)
            {
                isAlive = false;
                ChangeAnimationState(PLAYER_DEATH);
                //anim.SetTrigger("isDeath");
            }
            else
            {
                ChangeAnimationState(PLAYER_HURT);
                //anim.SetTrigger("isHurt");
            }
        }
        if (collision.gameObject.CompareTag("Wall"))
        {
            isWall = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            isWall = false;
        }
    }


    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    void TakeDame(int dame)
    {
        currentHealth -= dame;
    }

    public void Revival()
    {
        isAlive = true;
        currentHealth = maxHealth;
        ChangeAnimationState(PLAYER_IDE);
        //anim.SetInteger("state", (int)movementState.ide);
    }
}
