using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Team Team { get; private set; }
    public Cell Cell { get; private set; }
    public bool King { get; private set; }
    private BattleController battle;
    private Transform crown;

    public void Init(Team team, Cell cell, BattleController owner, Color color)
    {
        Team = team; battle = owner;
        SetCell(cell);
        GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "Disc";
        Destroy(disc.GetComponent<Collider>());
        disc.transform.SetParent(transform, false);
        disc.transform.localPosition = Vector3.zero;
        disc.transform.localScale = new Vector3(.74f, .105f, .74f);
        SetColor(disc, color);
        GameObject inset = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        inset.name = "Inset";
        Destroy(inset.GetComponent<Collider>());
        inset.transform.SetParent(transform, false);
        inset.transform.localPosition = new Vector3(0, .105f, 0);
        inset.transform.localScale = new Vector3(.55f, .025f, .55f);
        SetColor(inset, Color.Lerp(color, Color.white, .18f));
        GameObject ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        ring.name = "Crown";
        Destroy(ring.GetComponent<Collider>());
        ring.transform.SetParent(transform, false);
        ring.transform.localPosition = new Vector3(0, .15f, 0);
        ring.transform.localScale = new Vector3(.32f, .035f, .32f);
        SetColor(ring, new Color(1f, .66f, .18f));
        crown = ring.transform;
        crown.gameObject.SetActive(false);
    }

    private static void SetColor(GameObject go, Color color)
    {
        var b = new MaterialPropertyBlock();
        b.SetColor("_Color", color); b.SetColor("_BaseColor", color);
        go.GetComponent<Renderer>().SetPropertyBlock(b);
    }

    public void SetCell(Cell cell)
    {
        if (Cell != null && Cell.Occupant == this) Cell.Occupant = null;
        Cell = cell;
        if (cell != null) cell.Occupant = this;
    }

    public void Promote()
    {
        King = true;
        crown.gameObject.SetActive(true);
    }

    public void OnPointerEnter(PointerEventData e) { if (Cell != null) battle.Hover(Cell); }
    public void OnPointerExit(PointerEventData e) { if (Cell != null) battle.Unhover(Cell); }
    public void OnPointerClick(PointerEventData e)
    {
        if (e.button == PointerEventData.InputButton.Left && Cell != null) battle.Click(Cell);
    }
}
