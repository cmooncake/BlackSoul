using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningFrameRateProbe : MonoBehaviour
{
    [SerializeField]
    private int targetFps = 30;

    private int previousTargetFps;
    private int previousVSync;
    private Vector3 startPosition;
    private float elapsed;
    private int frames;

    private void OnEnable()
    {
        previousTargetFps = Application.targetFrameRate;
        previousVSync = QualitySettings.vSyncCount;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFps;

        startPosition = transform.position;
        elapsed = 0f;
        frames = 0;
    }

    private void Update()
    {
        // 请独立补全，要求见下方。
        Vector3 direction = Vector3.forward;
        transform.position += direction*2f*Time.deltaTime;
        elapsed += Time.deltaTime;
        frames++;
        if(elapsed>=3f)
            Finish();
    }

    private void Finish()
    {
        float distance = Vector3.Distance(startPosition, transform.position);

        Debug.Log(
            $"目标FPS：{targetFps}，帧数：{frames}，" +
            $"累计时间：{elapsed:F3}，平均FPS：{frames / elapsed:F1}，" +
            $"距离：{distance:F3}，平均速度：{distance / elapsed:F3}",
            this);

        enabled = false;
    }

    private void OnDisable()
    {
        Application.targetFrameRate = previousTargetFps;
        QualitySettings.vSyncCount = previousVSync;
    }
}