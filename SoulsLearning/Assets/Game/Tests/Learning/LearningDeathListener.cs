using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningDeathListener : MonoBehaviour
{
    [SerializeField]
    private LearningHealth targetHealth;

    private void OnEnable()
    {
        if(targetHealth == null)
        {
            Debug.LogError("死亡监听器没有配置目标。", this);
            return ;
        }

        targetHealth.Died += HandleDied;
    }

    private void OnDisable()
    {
        if (targetHealth != null)
        {
            targetHealth.Died -= HandleDied;
        }
    }

    private void HandleDied()
    {
        Debug.Log(
            $"收到死亡通知，目标生命值：{targetHealth.CurrentHealth}",
            this);
    }
}
