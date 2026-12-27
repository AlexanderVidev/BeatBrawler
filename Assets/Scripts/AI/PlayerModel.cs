using System.Collections.Generic;
using UnityEngine;

public class PlayerModel : MonoBehaviour
{
    private readonly List<string> playerMoveHistory = new();
    [SerializeField] private int maxHistory = 5;

    internal (int beat, CombatAction action)? LastObservation { get; private set; }

    public void ClearHistory()
    {
        playerMoveHistory.Clear();
        LastObservation = null;
    }

    internal void ObserveBeat(int beat, CombatAction action)
    {
        if (beat >= 0) LastObservation = (beat, action);
        if (action == CombatAction.Idle) return;

        string move = action == CombatAction.Attack ? "attack" : "block";
        playerMoveHistory.Add(move);
        if (playerMoveHistory.Count > maxHistory && playerMoveHistory.Count > 0)
            playerMoveHistory.RemoveAt(0);
    }

    public List<string> GetLastNMoves(int n)
    {
        n = Mathf.Clamp(n, 0, playerMoveHistory.Count);
        return playerMoveHistory.GetRange(playerMoveHistory.Count - n, n);
    }
}
