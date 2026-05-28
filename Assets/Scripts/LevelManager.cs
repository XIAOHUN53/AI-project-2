using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;
    public static LevelManager Instance => instance;

    private GameObject canvasObj;
    private GameObject winUIParent;
    private Text winText;
    private Text subText;
    private Button continueBtn;
    private Text levelTitleText;
    private bool hasWon = false;
    private int totalLevels = 3;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // 确保场景中有 EventSystem（UI按钮必需）
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSys = new GameObject("EventSystem");
            eventSys.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSys.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            DontDestroyOnLoad(eventSys);
        }

        CreatePersistentUI();
    }

    void Start()
    {
        UpdateLevelTitle();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateLevelTitle();
    }

    void CreatePersistentUI()
    {
        canvasObj = new GameObject("LevelCanvas");
        canvasObj.transform.SetParent(transform);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // 关卡标题（右上角）
        GameObject titleObj = UI_MakeText("LevelTitle", canvasObj.transform, font, 24, Color.white, TextAnchor.UpperRight, new Vector2(1, 1), new Vector2(-30, -20), new Vector2(300, 40));
        levelTitleText = titleObj.GetComponent<Text>();
        titleObj.AddComponent<Outline>().effectColor = Color.black;

        // ======= 通关 UI =======
        winUIParent = new GameObject("WinUIParent");
        winUIParent.transform.SetParent(canvasObj.transform, false);
        winUIParent.SetActive(false);

        // 遮罩
        GameObject mask = new GameObject("Mask");
        mask.transform.SetParent(winUIParent.transform, false);
        Image maskImg = mask.AddComponent<Image>();
        maskImg.color = new Color(0, 0, 0, 0.7f);
        RectTransform maskRect = mask.GetComponent<RectTransform>();
        maskRect.anchorMin = Vector2.zero;
        maskRect.anchorMax = Vector2.one;
        maskRect.sizeDelta = Vector2.zero;

        // 胜利文字
        winText = UI_MakeText("WinText", winUIParent.transform, font, 50, Color.yellow, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(500, 80)).GetComponent<Text>();
        winText.gameObject.AddComponent<Outline>().effectColor = Color.black;
        winText.text = "恭喜通关！";

        // 副标题
        subText = UI_MakeText("SubText", winUIParent.transform, font, 28, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0, 20), new Vector2(500, 50)).GetComponent<Text>();
        subText.text = "准备好挑战下一关了吗？";

        // 继续按钮
        GameObject btnObj = UI_MakeButton("ContinueBtn", winUIParent.transform, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(220, 60));
        continueBtn = btnObj.GetComponent<Button>();
        continueBtn.onClick.AddListener(OnContinueClicked);
        UI_MakeText("BtnText", btnObj.transform, font, 26, Color.white, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(220, 60)).GetComponent<Text>().text = "继续下一关";
    }

    GameObject UI_MakeText(string name, Transform parent, Font font, int fontSize, Color color, TextAnchor align, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text txt = go.AddComponent<Text>();
        txt.font = font;
        txt.fontSize = fontSize;
        txt.color = color;
        txt.alignment = align;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return go;
    }

    GameObject UI_MakeButton(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0.2f, 0.7f, 0.3f);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        Button btn = go.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.3f, 0.8f, 0.4f);
        cb.pressedColor = new Color(0.1f, 0.5f, 0.2f);
        btn.colors = cb;
        return go;
    }

    void UpdateLevelTitle()
    {
        int level = MazeGenerator.CurrentLevel;
        string[] names = { "翠绿迷宫", "沙漠迷踪", "冰晶迷宫" };
        levelTitleText.text = $"第 {level + 1} 关 - {names[level]}";
    }

    public void OnLevelComplete()
    {
        if (hasWon) return;
        hasWon = true;

        // 暂停玩家，但不冻结 Time.timeScale（保证 UI 可点击）
        Rigidbody playerRb = FindPlayerRigidbody();
        if (playerRb != null)
        {
            playerRb.velocity = Vector3.zero;
            playerRb.angularVelocity = Vector3.zero;
            playerRb.isKinematic = true;
        }

        int level = MazeGenerator.CurrentLevel;
        if (level >= totalLevels - 1)
        {
            winText.text = "全部通关！";
            subText.text = "你是迷宫大师！";
            continueBtn.gameObject.SetActive(false);
        }
        else
        {
            winText.text = "恭喜通关！";
            subText.text = "准备好挑战下一关了吗？";
            continueBtn.gameObject.SetActive(true);
        }

        winUIParent.SetActive(true);
    }

    public void OnContinueClicked()
    {
        hasWon = false;
        winUIParent.SetActive(false);

        int level = MazeGenerator.CurrentLevel;
        if (level >= totalLevels - 1)
            MazeGenerator.CurrentLevel = 0;
        else
            MazeGenerator.CurrentLevel++;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Update()
    {
        if (hasWon && Input.GetKeyDown(KeyCode.R))
            OnContinueClicked();
    }

    Rigidbody FindPlayerRigidbody()
    {
        GameObject player = GameObject.FindWithTag("Player");
        return player != null ? player.GetComponent<Rigidbody>() : null;
    }
}