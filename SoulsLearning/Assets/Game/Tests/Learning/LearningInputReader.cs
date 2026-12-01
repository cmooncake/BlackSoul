using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class LearningInputReader : MonoBehaviour
{
    private GameInput input;

    public Vector2 Move{get; private set;}

    public Vector2 Look { get; private set; }

    public Vector2 LookStick { get; private set; }

    public event System.Action MenuToggleRequested;

    private void Awake()
    {
        input = new GameInput();
    }

    private void OnEnable()
    {
        input.GamePlay.Move.performed += HandleMove;
        input.GamePlay.Move.canceled += HandleMove;
        input.GamePlay.Attack.performed += HandleAttack;
        input.GamePlay.Look.performed += HandleLook;
        input.GamePlay.Look.canceled += HandleLook;
        input.GamePlay.LookStick.performed += HandleLookStick;
        input.GamePlay.LookStick.canceled += HandleLookStick;

        input.GamePlay.Enable();

        input.Global.ToggleMenu.performed += HandleToggleMenu;
        input.Global.Enable();
    }

    private void HandleMove(InputAction.CallbackContext context)
    {
        Move = context.ReadValue<Vector2>();
        Debug.Log($"移动输入：{Move}", this);
    }

    private void HandleLook(InputAction.CallbackContext context)
    {
        Look = context.ReadValue<Vector2>();
    }

    private void HandleLookStick(InputAction.CallbackContext context)
    {
        LookStick = context.ReadValue<Vector2>();
    }

    private void OnDisable()
    {
        input.GamePlay.Move.performed -= HandleMove;
        input.GamePlay.Move.canceled -= HandleMove;
        input.GamePlay.Attack.performed -= HandleAttack;
        input.GamePlay.Look.performed -= HandleLook;
        input.GamePlay.Look.canceled -= HandleLook;
        input.GamePlay.LookStick.performed -= HandleLookStick;
        input.GamePlay.LookStick.canceled -= HandleLookStick;

        input.Global.ToggleMenu.performed -= HandleToggleMenu;
        input.Disable();
        Move = Vector2.zero;
        Look = Vector2.zero;
        LookStick = Vector2.zero;
    }

    private void OnDestroy()
    {
        input.Dispose();
    }

    private void HandleAttack(InputAction.CallbackContext context)
    {
        Debug.Log("收到一次攻击请求", this);
    }

    public void SetGameplayEnabled(bool enabled)
    {
        if (enabled)
        {
            input.GamePlay.Enable();
        }
        else
        {
            input.GamePlay.Disable();
            Move = Vector2.zero;
            Look = Vector2.zero;
            LookStick = Vector2.zero;
        }
    }

    private void HandleToggleMenu(InputAction.CallbackContext context)
    {
        MenuToggleRequested?.Invoke();
    }
}
