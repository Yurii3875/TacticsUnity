public sealed class SelectCommand : IGameplayCommand
{
    private readonly BattleController battle;
    public SelectCommand(BattleController battle) { this.battle = battle; }
    public void Interact(Cell cell) { battle.Select(cell); }
}
