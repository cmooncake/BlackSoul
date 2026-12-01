using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class LearningCharactorMotor : MonoBehaviour
{
     [SerializeField]
    private LearningInputReader inputReader;

    [SerializeField, Min(0f)]
    private float speed = 2f;

    [SerializeField]
    private Transform visualRoot;

    private float turnSpeed = 540f;

    public Vector3 facingDirection => visualRoot.forward;

    private CharacterController controller;

    [SerializeField]
    private float gravity = -20f;

    private float verticalVelocity;

    private bool previousGrounded;

    [SerializeField]
    private Transform movementReference;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        if (inputReader == null || movementReference==null || visualRoot==null)
        {
            Debug.LogError("角色移动组件缺少输入读取器、移动参考或视觉根节点。", this);
            enabled = false;
        }
    }

    private void Update()
    {
        float dt = Time.deltaTime;

        if(dt <= 0f)
             return;
        
        Vector2 moveInput = Vector2.zero;

        if (inputReader != null && inputReader.isActiveAndEnabled)
        {
            moveInput = Vector2.ClampMagnitude(inputReader.Move, 1f);
        }

        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * dt;

        Vector3 forward = Vector3.ProjectOnPlane(
            movementReference.forward,
            Vector3.up).normalized;

        Vector3 right = Vector3.Cross(Vector3.up, forward);

        Vector3 horizontalVelocity =
            (right * moveInput.x + forward * moveInput.y) * speed;

        Vector3 velocity = horizontalVelocity;
        velocity.y = verticalVelocity;

        if (horizontalVelocity.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(
                horizontalVelocity.normalized,
                Vector3.up);

            visualRoot.rotation = Quaternion.RotateTowards(
                visualRoot.rotation,
                targetRotation,
                turnSpeed * dt);
        }

        CollisionFlags flags = controller.Move(velocity * dt);
        bool grounded = controller.isGrounded;

        if(grounded != previousGrounded)
        {
            Debug.Log(
            $"接地：{grounded}，碰撞：{flags}，" +
            $"Y：{transform.position.y:F3}，" +
            $"竖直速度：{verticalVelocity:F3}",
            this);
        }
        previousGrounded = grounded;
    }
}
