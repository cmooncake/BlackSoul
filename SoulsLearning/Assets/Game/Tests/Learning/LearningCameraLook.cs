using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class LearningCameraLook : MonoBehaviour
{
    [SerializeField]
    private LearningInputReader inputReader;

    [SerializeField, Min(0f)]
    private float mouseSensitivity = 0.1f;

    [SerializeField, Min(0f)]
    private float stickTurnSpeed = 180f;

    [SerializeField]
    private float minPitch = -30f;

    [SerializeField]
    private float maxPitch = 70f;

    private float yaw;
    private float pitch;

    private void Awake()
    {
        if (inputReader == null)
        {
            Debug.LogError("视角组件缺少输入读取器。", this);
            enabled = false;
            return;
        }

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = Mathf.DeltaAngle(0f, angles.x);
    }

    private void Update()
    {
        if (inputReader == null ||
            !inputReader.isActiveAndEnabled ||
            Cursor.lockState != CursorLockMode.Locked)
        {
            return;
        }

        Vector2 mouseAngle = inputReader.Look * mouseSensitivity;

        Vector2 stickAngle =
            inputReader.LookStick * stickTurnSpeed * Time.deltaTime;

        Vector2 angleDelta = mouseAngle + stickAngle;

        yaw += angleDelta.x;
        pitch -= angleDelta.y;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }
}
