using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningDamageTester : MonoBehaviour
{
    
    private LearningHealth targetHealth;

    private void Awake()
    {
        targetHealth = GetComponent<LearningHealth>();
    }

    private void Start()
    {
        if(targetHealth == null)
        {
            Debug.LogError("没有配置目标生命值组件。", this);
            return;
        }

        targetHealth.TakeDamage(30);
        targetHealth.TakeDamage(30);
        targetHealth.TakeDamage(200);
        targetHealth.TakeDamage(10);
    }
}