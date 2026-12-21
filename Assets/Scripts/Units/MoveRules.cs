using System.Collections.Generic;

public struct Move
{
    public Cell Destination;
    public Unit Captured;
    public bool IsCapture { get { return Captured != null; } }
    public Move(Cell destination, Unit captured = null)
    {
        Destination = destination; Captured = captured;
    }
}

public static class MoveRules
{
    private static readonly int[] Directions = { -1, 1 };

    public static List<Move> GetMoves(Battlefield board, Unit unit, bool capturesOnly = false)
    {
        var result = new List<Move>();
        if (unit == null || unit.Cell == null) return result;
        Cell origin = unit.Cell;
        foreach (int dx in Directions)
        foreach (int dy in Directions)
        {
            if (unit.King)
            {
                Unit victim = null;
                for (int step = 1; step < 8; step++)
                {
                    Cell next = board.At(origin.X + dx * step, origin.Y + dy * step);
                    if (next == null) break;
                    if (next.Occupant != null)
                    {
                        if (victim != null || next.Occupant.Team == unit.Team) break;
                        victim = next.Occupant;
                    }
                    else if (victim != null) result.Add(new Move(next, victim));
                    else if (!capturesOnly) result.Add(new Move(next));
                }
                continue;
            }

            Cell adjacent = board.At(origin.X + dx, origin.Y + dy);
            if (adjacent == null) continue;
            if (adjacent.Occupant == null)
            {
                int forward = unit.Team == Team.White ? 1 : -1;
                if (!capturesOnly && dx == forward) result.Add(new Move(adjacent));
            }
            else if (adjacent.Occupant.Team != unit.Team)
            {
                Cell landing = board.At(origin.X + 2 * dx, origin.Y + 2 * dy);
                if (landing != null && landing.Occupant == null)
                    result.Add(new Move(landing, adjacent.Occupant));
            }
        }
        return result;
    }

    public static bool HasCapture(Battlefield board, Unit unit)
    {
        return GetMoves(board, unit, true).Count > 0;
    }
}
