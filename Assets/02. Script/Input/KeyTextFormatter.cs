using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

public static class KeyTextFormatter
{
    private static readonly Regex Pattern = new Regex(@"\{([\w/]+)\}");

    public static string Format(string text, InputActionAsset asset, string bindingGroup = null)
    {
        if (string.IsNullOrEmpty(text) || asset == null) return text;

        return Pattern.Replace(text, match =>
        {
            string actionName = match.Groups[1].Value;
            InputAction action = asset.FindAction(actionName);

            if (action == null)
            {
                Debug.LogWarning($"[KeyTextFormatter] '{actionName}' 액션을 찾을 수 없습니다.");
                return match.Value;
            }

            string display = null;

            if (!string.IsNullOrEmpty(bindingGroup))
                display = action.GetBindingDisplayString(InputBinding.MaskByGroup(bindingGroup));

            if (string.IsNullOrEmpty(display))
                display = action.GetBindingDisplayString();

            return string.IsNullOrEmpty(display) ? match.Value : display;
        });
    }
}