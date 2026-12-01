using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningVectorProbe : MonoBehaviour
{
    [SerializeField,Min(0)]
    private float speed = 2f;

    private void Update()
    {
        Vector3 startPosition = transform.position;
        Vector3 direction = transform.forward;
        Vector3 displacement = speed * Time.deltaTime * direction;

        transform.position = startPosition + displacement;

        Debug.Log(
            $"起点：{startPosition}，方向：{direction}，" +
            $"位移：{displacement}，终点：{transform.position}",
            this);
    }

}
