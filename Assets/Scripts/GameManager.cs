using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    private bool hasWon = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasWon)
        {
            hasWon = true;

            // 播放胜利音效
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlayWinSound();

            // 通知关卡管理器
            if (LevelManager.Instance != null)
                LevelManager.Instance.OnLevelComplete();
            else
                Debug.Log("恭喜通关！（LevelManager未初始化）");
        }
    }
}