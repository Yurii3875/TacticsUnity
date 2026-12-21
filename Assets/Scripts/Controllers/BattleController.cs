using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public sealed class BattleController : MonoBehaviour
{
    private Battlefield board;
    private PlayerController player;
    private BoardSettings settings;
    private IGameplayCommand selectCommand;
    private InputActionAsset actions;
    private Unit selected;
    private Cell hover;
    private Move? pending;
    private List<Move> available = new List<Move>();
    private bool forcedChain;
    private bool mandatoryCapture;
    public Team Turn { get; private set; } = Team.White;
    public string Message { get; private set; } = "Выберите шашку.";

    public void Init(Battlefield field, PlayerController controller, BoardSettings config, InputActionAsset input)
    {
        board = field; player = controller; settings = config;
        selectCommand = new SelectCommand(this);
        actions = input;
        if (actions != null)
        {
            actions.FindAction("Cancel", true).performed += OnCancel;
            actions.FindAction("Confirm", true).performed += OnConfirm;
            actions.Enable();
        }
        RefreshTurn();
    }

    private void OnDestroy()
    {
        if (actions == null) return;
        actions.FindAction("Cancel").performed -= OnCancel;
        actions.FindAction("Confirm").performed -= OnConfirm;
        actions.Disable();
    }

    public void Click(Cell cell)
    {
        if (actions != null && selectCommand != null) selectCommand.Interact(cell);
    }

    public void Select(Cell cell)
    {
        if (player.Busy || cell == null) return;
        foreach (Move move in available)
        {
            if (move.Destination != cell) continue;
            pending = move;
            Message = "Пробел — подтвердить, Esc — отменить.";
            Redraw();
            return;
        }
        if (forcedChain) return;
        Unit unit = cell.Occupant;
        if (unit == null || unit.Team != Turn || (mandatoryCapture && !MoveRules.HasCapture(board, unit))) return;
        selected = unit;
        pending = null;
        available = MoveRules.GetMoves(board, unit, mandatoryCapture);
        Message = available.Count > 0 ? "Выберите подсвеченную клетку." : "У этой шашки нет ходов.";
        Redraw();
    }

    public void Hover(Cell cell) { hover = cell; Redraw(); }
    public void Unhover(Cell cell) { if (hover == cell) hover = null; Redraw(); }
    private void OnCancel(InputAction.CallbackContext ctx) { Cancel(); }
    private void OnConfirm(InputAction.CallbackContext ctx) { Confirm(); }

    public void Cancel()
    {
        if (player.Busy) return;
        pending = null;
        if (forcedChain)
        {
            Message = "Продолжите взятие этой шашкой.";
            Redraw(); return;
        }
        selected = null; available.Clear();
        Message = mandatoryCapture ? "Обязательно взятие. Выберите шашку для взятия." : "Выберите шашку.";
        Redraw();
    }

    public void Confirm()
    {
        if (player.Busy || selected == null || !pending.HasValue) return;
        Unit moving = selected;
        Move move = pending.Value;
        pending = null; available.Clear(); hover = null;
        board.ClearMarks();
        Message = "Выполняется ход…";
        player.Execute(board, moving, move, settings.moveDuration, () =>
        {
            if (move.IsCapture && MoveRules.HasCapture(board, moving))
            {
                forcedChain = true;
                selected = moving;
                available = MoveRules.GetMoves(board, moving, true);
                Message = "Продолжите взятие этой шашкой.";
                Redraw();
            }
            else
            {
                Turn = Turn == Team.White ? Team.Black : Team.White;
                selected = null; forcedChain = false; available.Clear();
                RefreshTurn();
            }
        });
    }

    private void RefreshTurn()
    {
        mandatoryCapture = false;
        bool anyMove = false;
        foreach (Unit unit in board.Units)
        {
            if (unit.Team != Turn) continue;
            if (MoveRules.HasCapture(board, unit)) mandatoryCapture = true;
            if (MoveRules.GetMoves(board, unit).Count > 0) anyMove = true;
        }
        Message = !anyMove ? "Нет доступных ходов. Можно начать заново." :
            mandatoryCapture ? "Обязательно взятие. Выберите шашку для взятия." : "Выберите шашку.";
        Redraw();
        Debug.Log("Turn: " + Turn);
    }

    private void Redraw()
    {
        if (board == null || board.Cells == null) return;
        board.ClearMarks();
        if (hover != null && hover.Playable) hover.Paint(CellMark.Hover);
        if (selected != null && selected.Cell != null) selected.Cell.Paint(CellMark.Selected);
        foreach (Move move in available) move.Destination.Paint(move.IsCapture ? CellMark.Capture : CellMark.Move);
        if (pending.HasValue) pending.Value.Destination.Paint(CellMark.Pending);
    }

    public void Restart()
    {
        if (player.Busy) return;
        selected = null; hover = null; pending = null; forcedChain = false; available.Clear();
        Turn = Team.White;
        board.ResetBoard();
        RefreshTurn();
    }
}
