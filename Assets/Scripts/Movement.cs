using UnityEngine;


public class Movement : MonoBehaviour
{
    public Rigidbody rigidBody;
    public FixedJoystick fixedJoystick;
    public Animator animator;
    public float moveSpeed;
    public bool isRunning;
    public float turnSmoothTime = 0.1f;
    private float _turnSmoothVelocity;
    public Transform cam;

    public void PlayerCut()
    {
        animator.SetBool(Animator.StringToHash("isWalking"), false);
        animator.SetBool(Animator.StringToHash("isRunning"), false);
        animator.SetTrigger(Animator.StringToHash("isCut"));
    }

    private void PlayerMove()
    {
        float horizontal = fixedJoystick.Horizontal;
        float vertical = fixedJoystick.Vertical;
        Vector3 direction = new Vector3(horizontal, 0f, vertical).normalized;
        if (direction.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref _turnSmoothVelocity, turnSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            rigidBody.velocity = moveSpeed * moveDir.normalized;
            
        }
        moveSpeed = isRunning ? 8f : 5f;
        if (fixedJoystick.Horizontal != 0 || fixedJoystick.Vertical != 0)
        {
            if (isRunning)
            {
                animator.SetBool(Animator.StringToHash("isRunning"), true);
                animator.SetBool(Animator.StringToHash("isWalking"), false);
            }
            else
            {
                animator.SetBool(Animator.StringToHash("isWalking"), true);
                animator.SetBool(Animator.StringToHash("isRunning"), false);
            }
        }
        else
        {
            animator.SetBool(Animator.StringToHash("isWalking"), false);
            animator.SetBool(Animator.StringToHash("isRunning"), false);
        }
    }

    void FixedUpdate()
    {
        PlayerMove();
    }
}
