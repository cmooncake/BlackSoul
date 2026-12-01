using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningMovement : MonoBehaviour
{
    [SerializeField]
    private LearningInputReader inputReader;

    [SerializeField,Min(0)]
    private float speed = 2f;

    private void Awake()
    {
        if (inputReader == null)
        {
            Debug.LogError("移动组件没有配置输入读取器。", this);
            enabled = false;
        }
    }

    private void Update()
    {
        if (inputReader == null || !inputReader.isActiveAndEnabled)
        {
            return;
        }

        Vector2 move = Vector2.ClampMagnitude(inputReader.Move, 1f);
        Vector3 velocity = new Vector3(move.x, 0f, move.y) * speed;

        transform.position += velocity * Time.deltaTime;
    }
}
