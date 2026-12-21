using UnityEngine;

[CreateAssetMenu(menuName = "Tactics/Board settings")]
public class BoardSettings : ScriptableObject
{
    [Min(0.1f)] public float moveDuration = 0.32f;
    public Color lightSquare = new Color(0.73f, 0.81f, 0.79f);
    public Color darkSquare = new Color(0.13f, 0.25f, 0.29f);
    public Color whitePiece = new Color(0.92f, 0.82f, 0.59f);
    public Color blackPiece = new Color(0.30f, 0.43f, 0.53f);
}
