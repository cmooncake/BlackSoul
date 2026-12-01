using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LearningPauseController : MonoBehaviour
{
    [SerializeField]
    private LearningInputReader inputReader;

    [SerializeField]
    private GameObject pausePanel;

    private float previousTimeScale;

    public bool IsPaused { get; private set; }

    private void Awake()
    {
        if (inputReader == null || pausePanel == null)
        {
            Debug.LogError("暂停控制器缺少输入读取器或面板引用。", this);
            enabled = false;
            return;
        }

        pausePanel.SetActive(false);
    }

    private void OnEnable()
    {
        inputReader.MenuToggleRequested += TogglePause;
        SetCursorCaptured(true);
    }

    private void TogglePause()
    {
        SetPaused(!IsPaused);
    }

    public void SetPaused(bool paused)
    {
        if (IsPaused == paused)
        {
            return;
        }

        if (paused)
        {
            previousTimeScale = Time.timeScale;
        }

        IsPaused = paused;
        SetCursorCaptured(!paused);

        inputReader.SetGameplayEnabled(!paused);
        pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : previousTimeScale;

        Debug.Log(
            $"暂停：{IsPaused}，timeScale：{Time.timeScale}",
            this);
    }


    private void OnDisable()
    {
        if (inputReader != null)
        {
            inputReader.MenuToggleRequested -= TogglePause;
        }

        if (!IsPaused)
        {
            return;
        }

        Time.timeScale = previousTimeScale;
        IsPaused = false;

        if (pausePanel != null)
        {
            pausePanel.SetActive(false);
        }

        if (inputReader != null && inputReader.isActiveAndEnabled)
        {
            inputReader.SetGameplayEnabled(true);
        }

        SetCursorCaptured(false);
    }

    private void SetCursorCaptured(bool captured)
    {
        Cursor.lockState = captured
            ? CursorLockMode.Locked
            : CursorLockMode.None;

        Cursor.visible = !captured;
    }
}
