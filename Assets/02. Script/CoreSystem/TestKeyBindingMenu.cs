using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class TestKeyBindingMenu : MonoBehaviour
{
    [Serializable]
    public class Entry
    {
        public string actionName;     // Jump, Grab, Run, Move ...
        public string compositePart;  // Move일 때만: up / down / left / right (일반 액션은 비워두기)
        public Button button;
        public TMP_Text keyText;
    }

    [SerializeField] private string gameplayMapName = "Player";
    [SerializeField] private GameObject panel;
    [SerializeField] private Entry[] entries;
    [SerializeField] private Button resetButton;
    [SerializeField] private _02._Script.Input.InputSystem inputSystem;

    private const string SaveKey = "rebinds";
    private InputActionAsset inputAsset;

    private InputActionMap gameplayMap;
    private InputActionRebindingExtensions.RebindingOperation rebindOp;
    private bool isRebinding;
    private int lastRebindEndFrame = -1;
    private int rebindStartFrame = -1;

    private void Awake()
    {
        inputAsset = inputSystem.Asset;
        gameplayMap = inputAsset.FindActionMap(gameplayMapName, true);

        string json = PlayerPrefs.GetString(SaveKey, "");
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                inputAsset.LoadBindingOverridesFromJson(json);
            }
            catch (Exception ex)
            {
                // 저장값이 깨져 있으면 버리고 기본값으로 시작
                Debug.LogWarning($"저장된 키 설정이 손상되어 초기화합니다: {ex.Message}");
                inputAsset.RemoveAllBindingOverrides();
                PlayerPrefs.DeleteKey(SaveKey);
            }
        }

        SanitizeOverrides();

        foreach (var e in entries)
        {
            var entry = e;
            entry.button.onClick.AddListener(() => StartRebind(entry));
        }

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetToDefaults);
    }

    private void Start()
    {
        gameplayMap.Enable();
        panel.SetActive(false);
        RefreshAll();
    }

    public void OpenClosePanel()
    {
        SetPanel(!panel.activeSelf);
    }

    public void SetPanel(bool open)
    {
        panel.SetActive(open);

        if (open)
        {
            gameplayMap.Disable();
            RefreshAll();
        }
        else
        {
            CancelRebind(); // 패널 닫을 때 대기 중인 리바인딩 취소
            gameplayMap.Enable();
        }
    }

    // ── 바인딩 인덱스 찾기 ──────────────────────────────
    private InputAction GetAction(Entry entry)
    {
        return inputAsset.FindAction($"{gameplayMapName}/{entry.actionName}", true);
    }

    private int GetBindingIndex(InputAction action, Entry entry)
    {
        var bindings = action.bindings;

        for (int i = 0; i < bindings.Count; i++)
        {
            var b = bindings[i];

            if (!string.IsNullOrEmpty(entry.compositePart))
            {
                // 컴포지트 파트 (up/down/left/right) 중 키보드 바인딩 찾기
                if (b.isPartOfComposite &&
                    string.Equals(b.name, entry.compositePart, StringComparison.OrdinalIgnoreCase) &&
                    IsKeyboardBinding(b))
                    return i;
            }
            else
            {
                // 일반 액션: 컴포지트가 아닌 첫 키보드 바인딩
                if (!b.isComposite && !b.isPartOfComposite &&
                    IsKeyboardBinding(b))
                    return i;
            }
        }

        Debug.LogWarning($"[{entry.actionName}/{entry.compositePart}] 키보드 바인딩을 못 찾음");
        return -1;
    }
    // ────────────────────────────────────────────────────

    // ── 기본 키 ────────────────────────────────────────
    // 이동: 방향키 / 점프: Z / 잡기(공격): X / 달리기: Shift
    private static string GetDefaultPath(Entry entry)
    {
        if (!string.IsNullOrEmpty(entry.compositePart))
        {
            switch (entry.compositePart.ToLowerInvariant())
            {
                case "up": return "<Keyboard>/upArrow";
                case "down": return "<Keyboard>/downArrow";
                case "left": return "<Keyboard>/leftArrow";
                case "right": return "<Keyboard>/rightArrow";
            }
            return null;
        }

        switch (entry.actionName.ToLowerInvariant())
        {
            case "jump": return "<Keyboard>/z";
            case "attack": return "<Keyboard>/x";
            case "run": return "<Keyboard>/shift"; // 좌/우 쉬프트 모두 인식
        }
        return null;
    }

    public void ResetToDefaults()
    {
        if (isRebinding) return; // 리바인딩 중에는 무시

        // 꼬인 저장값까지 전부 제거하고 시작
        inputAsset.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(SaveKey);

        foreach (var e in entries)
        {
            string defaultPath = GetDefaultPath(e);
            if (defaultPath == null)
            {
                Debug.LogWarning($"[{e.actionName}/{e.compositePart}] 기본 키가 정의되지 않음");
                continue;
            }

            var action = GetAction(e);
            int index = GetBindingIndex(action, e);
            if (index < 0) continue;

            action.ApplyBindingOverride(index, defaultPath);
        }

        PlayerPrefs.SetString(SaveKey, inputAsset.SaveBindingOverridesAsJson());
        PlayerPrefs.Save();

        RefreshAll();
    }
    // ────────────────────────────────────────────────────

    // 원본 path(에셋 값)도 같이 검사 → 오버라이드가 깨져도 바인딩을 찾을 수 있음
    private static bool IsKeyboardBinding(InputBinding b)
    {
        return (b.path != null && b.path.StartsWith("<Keyboard>")) ||
               (b.effectivePath != null && b.effectivePath.StartsWith("<Keyboard>"));
    }

    // 키보드 바인딩인데 오버라이드가 키보드 경로가 아니면(빈 값 등) 깨진 것 → 제거
    private void SanitizeOverrides()
    {
        bool changed = false;

        foreach (var action in inputAsset)
        {
            var bindings = action.bindings;
            for (int i = 0; i < bindings.Count; i++)
            {
                var b = bindings[i];
                if (b.overridePath == null) continue;
                if (b.path == null || !b.path.StartsWith("<Keyboard>")) continue;

                if (!b.overridePath.StartsWith("<Keyboard>"))
                {
                    action.RemoveBindingOverride(i);
                    changed = true;
                }
            }
        }

        if (changed)
        {
            PlayerPrefs.SetString(SaveKey, inputAsset.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }
    }

    private void StartRebind(Entry entry)
    {
        if (isRebinding) return;

        var action = GetAction(entry);
        int index = GetBindingIndex(action, entry);
        if (index < 0) return;

        isRebinding = true;
        rebindStartFrame = Time.frameCount;
        entry.keyText.text = "Press any Key...";
        action.Disable();

        rebindOp = action.PerformInteractiveRebinding(index)
            .WithControlsHavingToMatchPath("<Keyboard>")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(op => FinishRebind(entry, true))
            .OnCancel(op => FinishRebind(entry, false))
            .Start();
    }

    private void FinishRebind(Entry entry, bool save)
    {
        rebindOp.Dispose();
        rebindOp = null;
        isRebinding = false;
        lastRebindEndFrame = Time.frameCount;

        if (save)
        {
            PlayerPrefs.SetString(SaveKey, inputAsset.SaveBindingOverridesAsJson());
            PlayerPrefs.Save();
        }

        RefreshAll();
    }

    private void RefreshAll()
    {
        foreach (var e in entries)
        {
            var action = GetAction(e);
            int index = GetBindingIndex(action, e);
            e.keyText.text = index >= 0 ? action.GetBindingDisplayString(index) : "-";
        }
    }

    // 키 입력 대기 중 마우스로 다른 곳을 클릭하면 리바인딩 취소
    private void Update()
    {
        if (!isRebinding || rebindOp == null) return;
        if (Time.frameCount == rebindStartFrame) return; // 시작 클릭과 같은 프레임이면 무시

        var mouse = Mouse.current;
        if (mouse != null &&
            (mouse.leftButton.wasPressedThisFrame ||
             mouse.rightButton.wasPressedThisFrame ||
             mouse.middleButton.wasPressedThisFrame))
        {
            CancelRebind();
        }
    }

    private void CancelRebind()
    {
        if (!isRebinding || rebindOp == null) return;
        rebindOp.Cancel(); // OnCancel → FinishRebind(entry, false) → 텍스트 복구
    }

    private void OnDisable()
    {
        rebindOp?.Dispose();
        rebindOp = null;
        isRebinding = false;
        Time.timeScale = 1f;
    }
}