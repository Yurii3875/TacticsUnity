using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public Unit Occupant { get; set; }
    public bool Playable { get { return (X + Y) % 2 == 1; } }
    private BattleController battle;
    private Renderer surface;
    private Color baseColor;
    private MaterialPropertyBlock block;

    public void Init(int x, int y, BattleController owner, Color color)
    {
        X = x; Y = y; battle = owner; baseColor = color;
        surface = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();
        Paint(CellMark.None);
    }

    public void Paint(CellMark mark)
    {
        Color c = baseColor;
        switch (mark)
        {
            case CellMark.Hover: c = new Color(0.32f, 0.57f, 0.57f); break;
            case CellMark.Selected: c = new Color(0.95f, 0.67f, 0.23f); break;
            case CellMark.Move: c = new Color(0.22f, 0.70f, 0.57f); break;
            case CellMark.Capture: c = new Color(0.83f, 0.35f, 0.24f); break;
            case CellMark.Pending: c = new Color(0.98f, 0.78f, 0.31f); break;
        }
        block.SetColor("_Color", c);
        block.SetColor("_BaseColor", c);
        surface.SetPropertyBlock(block);
    }

    public void OnPointerEnter(PointerEventData e) { battle.Hover(this); }
    public void OnPointerExit(PointerEventData e) { battle.Unhover(this); }
    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left) battle.Click(this);
    }
}
