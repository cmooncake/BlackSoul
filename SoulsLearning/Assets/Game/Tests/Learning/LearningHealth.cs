using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningHealth : MonoBehaviour
{
    [SerializeField, Min(1)]
    private int maxHealth = 100;

    public int MaxHealth => maxHealth;

    public int CurrentHealth{get; private set;}

    public event System.Action Died;

    private void Awake()
    {
        CurrentHealth = maxHealth;

        Debug.Log(
            $"{name}: 当前生命值 {CurrentHealth}/{MaxHealth}",
            this);
    }
    // Start is called before the first frame update
    public void TakeDamage(int amount)
    {
        if(amount <= 0 || CurrentHealth <=0)
            return;
        
        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);

        Debug.Log(
        $"{name}: 受到 {amount} 点伤害，剩余 {CurrentHealth}/{MaxHealth}",
        this);
        if(CurrentHealth<=0)
        {
            Debug.Log(
            $"{name}:生命值归零，已死亡",
            this);
            Died?.Invoke();
        }
    }
}
