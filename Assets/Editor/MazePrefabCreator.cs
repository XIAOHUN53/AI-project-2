using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MazePrefabCreator : EditorWindow
{
    [MenuItem("迷宫游戏/一键生成预制体")]
    static void CreateAllPrefabs()
    {
        CreatePrefabsFolder();
        CreateMazeSetupPrefab();
        CreateLevelManagerPrefab();
        CreateAudioManagerPrefab();
        AssetDatabase.Refresh();
        Debug.Log("所有预制体已生成到 Assets/Prefabs/");
    }

    [MenuItem("迷宫游戏/设置当前场景")]
    static void SetupCurrentScene()
    {
        CreateAllPrefabs();

        // 清除旧场景的管理器
        var mazeGens = FindObjectsOfType<MazeGenerator>();
        foreach (var e in mazeGens) DestroyImmediate(e.gameObject);
        var levelMgrs = FindObjectsOfType<LevelManager>();
        foreach (var e in levelMgrs) if (e.gameObject.scene.name != "DontDestroyOnLoad") DestroyImmediate(e.gameObject);
        var audioMgrs = FindObjectsOfType<AudioManager>();
        foreach (var e in audioMgrs) if (e.gameObject.scene.name != "DontDestroyOnLoad") DestroyImmediate(e.gameObject);

        // 实例化预制体到场景
        GameObject mazeSetup = PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/MazeSetup.prefab")) as GameObject;
        GameObject levelManager = PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/LevelManager.prefab")) as GameObject;
        GameObject audioManager = PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/AudioManager.prefab")) as GameObject;

        // 确保 EventSystem
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSys = new GameObject("EventSystem");
            eventSys.AddComponent<EventSystem>();
            eventSys.AddComponent<StandaloneInputModule>();
        }

        EditorUtility.SetDirty(mazeSetup);
        EditorUtility.SetDirty(levelManager);
        EditorUtility.SetDirty(audioManager);

        Debug.Log("场景已设置完成！点击 Play 开始游戏。");
    }

    static void CreatePrefabsFolder()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
    }

    static void CreateMazeSetupPrefab()
    {
        GameObject go = new GameObject("MazeSetup");
        go.AddComponent<MazeGenerator>();
        SavePrefab(go, "MazeSetup.prefab");
    }

    static void CreateLevelManagerPrefab()
    {
        GameObject go = new GameObject("LevelManager");
        go.AddComponent<LevelManager>();
        SavePrefab(go, "LevelManager.prefab");
    }

    static void CreateAudioManagerPrefab()
    {
        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
        SavePrefab(go, "AudioManager.prefab");
    }

    static void SavePrefab(GameObject go, string name)
    {
        string path = "Assets/Prefabs/" + name;
        // 如果已存在，覆盖
        PrefabUtility.SaveAsPrefabAsset(go, path);
        DestroyImmediate(go);
    }
}