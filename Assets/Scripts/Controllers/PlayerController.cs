using System;
using System.Collections;
using UnityEngine;

public sealed class PlayerController : MonoBehaviour
{
    public bool Busy { get; private set; }

    public void Execute(Battlefield board, Unit unit, Move move, float duration, Action finished)
    {
        if (Busy) return;
        Busy = true;
        StartCoroutine(Animate(board, unit, move, Mathf.Max(.1f, duration), finished));
    }

    private IEnumerator Animate(Battlefield board, Unit unit, Move move, float duration, Action finished)
    {
        Vector3 start = unit.transform.position;
        Vector3 end = board.Position(move.Destination.X, move.Destination.Y);
        float elapsed = 0;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            Vector3 p = Vector3.Lerp(start, end, Mathf.SmoothStep(0, 1, t));
            p.y += Mathf.Sin(t * Mathf.PI) * .28f;
            unit.transform.position = p;
            yield return null;
        }
        unit.transform.position = end;
        unit.SetCell(move.Destination);
        if (move.IsCapture) board.Remove(move.Captured);
        if ((unit.Team == Team.White && move.Destination.X == 7) ||
            (unit.Team == Team.Black && move.Destination.X == 0)) unit.Promote();
        Busy = false;
        finished();
    }
}
