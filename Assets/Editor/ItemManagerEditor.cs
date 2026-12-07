// 반드시 Assets/.../Editor/ 폴더 안에 넣을 것
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[CustomEditor(typeof(ItemManager))]
public class ItemManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var manager = (ItemManager)target;

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox($"등록된 ScoreItem: {manager.ItemCount}개", MessageType.Info);

        GUI.backgroundColor = new Color(0.6f, 1f, 0.6f);
        if (GUILayout.Button("씬의 ScoreItem 전부 수집", GUILayout.Height(32)))
        {
            ItemCollector.Collect(manager, log: true);
        }
        GUI.backgroundColor = Color.white;

        EditorGUILayout.Space();
        DrawDefaultInspector();
    }
}

/// <summary>
/// 실제 수집 로직 + 메뉴 + 씬 저장 시 자동 수집.
/// </summary>
[InitializeOnLoad]
public static class ItemCollector
{
    static ItemCollector()
    {
        EditorSceneManager.sceneSaving -= OnSceneSaving;
        EditorSceneManager.sceneSaving += OnSceneSaving;
    }

    // 상단 메뉴: Tools > Item Manager > Collect All In Open Scenes
    [MenuItem("Tools/Item Manager/Collect All In Open Scenes")]
    private static void CollectAllMenu()
    {
        int managerCount = 0;
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            foreach (var manager in FindInScene<ItemManager>(SceneManager.GetSceneAt(i)))
            {
                Collect(manager, log: true);
                managerCount++;
            }
        }

        if (managerCount == 0)
            Debug.LogWarning("[ItemCollector] 열린 씬에 ItemManager가 없습니다.");
    }

    private static void OnSceneSaving(Scene scene, string path)
    {
        foreach (var manager in FindInScene<ItemManager>(scene))
        {
            if (manager.AutoCollectOnSave)
                Collect(manager, log: false);
        }
    }

    /// <summary>
    /// 매니저와 같은 씬에 있는 ScoreItem을 (비활성 오브젝트 포함) 전부 찾아 등록.
    /// </summary>
    public static void Collect(ItemManager manager, bool log)
    {
        if (manager == null) return;

        // 프리팹 에셋 자체를 편집 중일 때는 건드리지 않음
        if (EditorUtility.IsPersistent(manager)) return;

        var scene = manager.gameObject.scene;
        var found = FindInScene<ScoreItem>(scene)
            .OrderBy(GetHierarchyPath) // 순서 고정 → 매번 diff가 안 생김
            .ToList();

        // 변경 없으면 씬을 dirty로 만들지 않음
        var current = manager.Editor_Items;
        if (current != null && current.SequenceEqual(found))
        {
            if (log) Debug.Log($"[ItemCollector] '{scene.name}': 변경 없음 ({found.Count}개)", manager);
            return;
        }

        Undo.RecordObject(manager, "Collect ScoreItems");
        manager.Editor_SetItems(found);
        EditorUtility.SetDirty(manager);
        if (!Application.isPlaying)
            EditorSceneManager.MarkSceneDirty(scene);

        if (log) Debug.Log($"[ItemCollector] '{scene.name}': ScoreItem {found.Count}개 등록 완료", manager);
    }

    private static IEnumerable<T> FindInScene<T>(Scene scene) where T : Component
    {
        if (!scene.IsValid() || !scene.isLoaded) yield break;

        foreach (var root in scene.GetRootGameObjects())
        foreach (var comp in root.GetComponentsInChildren<T>(true)) // true = 비활성 포함
            yield return comp;
    }

    private static string GetHierarchyPath(Component c)
    {
        var t = c.transform;
        var path = $"{t.GetSiblingIndex():D5}";
        while (t.parent != null)
        {
            t = t.parent;
            path = $"{t.GetSiblingIndex():D5}/" + path;
        }
        return path;
    }
}
