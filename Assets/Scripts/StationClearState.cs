using UnityEngine;

public sealed class StationClearState : MonoBehaviour
{
    public bool IsCleared { get; private set; }
    private GUIStyle messageStyle;
    private Font japaneseFont;

    public void Clear()
    {
        if (IsCleared) return;
        IsCleared = true;
    }

    private void OnGUI()
    {
        if (!IsCleared) return;
        if (messageStyle == null)
        {
            japaneseFont = Font.CreateDynamicFontFromOSFont(new[] { "Yu Gothic", "Meiryo", "Arial Unicode MS" }, 32);
            messageStyle = new GUIStyle(GUI.skin.box) { alignment = TextAnchor.MiddleCenter, fontSize = 32, font = japaneseFont };
            messageStyle.normal.textColor = Color.white;
        }
        GUI.Box(new Rect((Screen.width - 360f) / 2f, (Screen.height - 90f) / 2f, 360f, 90f), "ステージクリア", messageStyle);
    }
}
