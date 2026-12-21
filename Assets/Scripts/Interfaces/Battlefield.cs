using System.Collections.Generic;
using UnityEngine;

public sealed class Battlefield : MonoBehaviour
{
    public const int Size = 8;
    public Cell[,] Cells { get; private set; }
    public readonly List<Unit> Units = new List<Unit>();
    private Transform objects;
    private BoardSettings settings;
    private BattleController battle;

    public void Init(BattleController owner, BoardSettings config)
    {
        battle = owner; settings = config;
        ResetBoard();
    }

    public Vector3 Position(int x, int y)
    {
        return new Vector3(x - 3.5f, 0.14f, 3.5f - y);
    }

    public Cell At(int x, int y)
    {
        return x >= 0 && x < Size && y >= 0 && y < Size ? Cells[x, y] : null;
    }

    public void ResetBoard()
    {
        if (objects != null) { objects.gameObject.SetActive(false); Destroy(objects.gameObject); }
        objects = new GameObject("Board and pieces").transform;
        objects.SetParent(transform, false);
        Units.Clear();
        Cells = new Cell[Size, Size];
        for (int x = 0; x < Size; x++)
        for (int y = 0; y < Size; y++)
        {
            GameObject tile = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tile.name = "Cell " + (char)('A' + x) + (y + 1);
            tile.transform.SetParent(objects, false);
            tile.transform.position = Position(x, y) + Vector3.down * .25f;
            tile.transform.localScale = new Vector3(.985f, .22f, .985f);
            Cell cell = tile.AddComponent<Cell>();
            cell.Init(x, y, battle, (x + y) % 2 == 1 ? settings.darkSquare : settings.lightSquare);
            Cells[x, y] = cell;
        }
        for (int x = 0; x < 3; x++)
        for (int y = 0; y < Size; y++)
        {
            if (At(x, y).Playable) Spawn(Team.White, At(x, y));
            if (At(7 - x, y).Playable) Spawn(Team.Black, At(7 - x, y));
        }
    }

    private void Spawn(Team team, Cell cell)
    {
        GameObject go = new GameObject(team + " piece");
        go.transform.SetParent(objects, false);
        go.transform.position = Position(cell.X, cell.Y);
        BoxCollider hit = go.AddComponent<BoxCollider>();
        hit.size = new Vector3(.74f, .25f, .74f);
        Unit unit = go.AddComponent<Unit>();
        unit.Init(team, cell, battle, team == Team.White ? settings.whitePiece : settings.blackPiece);
        Units.Add(unit);
    }

    public void Remove(Unit unit)
    {
        if (unit == null) return;
        unit.SetCell(null);
        Units.Remove(unit);
        unit.gameObject.SetActive(false);
        Destroy(unit.gameObject);
    }

    public void ClearMarks()
    {
        if (Cells == null) return;
        foreach (Cell cell in Cells) cell.Paint(CellMark.None);
    }
}
