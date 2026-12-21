using UnityEngine;

public sealed class GameInterface : MonoBehaviour
{
    private BattleController battle;
    private GUIStyle title, small, status, button;
    private Texture2D background;
    private Font font;

    public void Init(BattleController controller) { battle = controller; }

    private void Prepare()
    {
        if (title != null) return;
        font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "DejaVu Sans" }, 18);
        background = new Texture2D(1, 1);
        background.SetPixel(0, 0, Color.white);
        background.Apply();
        title = new GUIStyle(GUI.skin.label) { font = font, fontSize = 25, fontStyle = FontStyle.Bold };
        title.normal.textColor = new Color(.94f, .83f, .61f);
        small = new GUIStyle(GUI.skin.label) { font = font, fontSize = 15, wordWrap = true };
        small.normal.textColor = new Color(.70f, .79f, .80f);
        status = new GUIStyle(small) { fontSize = 18, fontStyle = FontStyle.Bold };
        status.normal.textColor = Color.white;
        button = new GUIStyle(GUI.skin.button) { font = font, fontSize = 15 };
    }

    private void Panel(Rect rect)
    {
        Color old = GUI.color;
        GUI.color = new Color(.09f, .15f, .18f);
        GUI.DrawTexture(rect, background);
        GUI.color = old;
    }

    private void OnGUI()
    {
        if (battle == null) return;
        Prepare();
        float scale = Mathf.Min(Screen.width / 900f, Screen.height / 650f);
        scale = Mathf.Max(.55f, scale);
        Matrix4x4 old = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float w = Screen.width / scale, h = Screen.height / scale;
        float top = h * .12f, bottom = h * .17f;
        Panel(new Rect(0, 0, w, top));
        GUI.Label(new Rect(24, 8, 320, 34), "GUNCU / TACTICS", title);
        GUI.Label(new Rect(25, 43, 400, 24), "Шашки / Два игрока", small);
        GUI.Label(new Rect(w - 235, 16, 215, 30), "Ход: " + (battle.Turn == Team.White ? "Белые" : "Чёрные"), status);
        Panel(new Rect(0, h - bottom, w, bottom));
        float y = h - bottom + 10;
        GUI.Label(new Rect(24, y, w - 260, 28), battle.Message, status);
        GUI.Label(new Rect(24, y + 32, w - 260, 40), "Выберите шашку и клетку. Пробел — ход, Esc — отмена.", small);
        if (GUI.Button(new Rect(w - 222, y + 3, 92, 34), "Ход", button)) battle.Confirm();
        if (GUI.Button(new Rect(w - 122, y + 3, 96, 34), "Отмена", button)) battle.Cancel();
        if (GUI.Button(new Rect(w - 122, y + 42, 96, 30), "Заново", button)) battle.Restart();
        GUI.matrix = old;
    }

    private void OnDestroy()
    {
        if (background != null) Destroy(background);
    }
}
