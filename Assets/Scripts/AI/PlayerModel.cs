/*Purpose: Tracks the player’s behavior so the AI can learn and react.

Responsibilities:

Record every player action (hit/block) in a history list.

Provide the last few moves to the AI when it needs to predict or counter the player.

Optional: Could also track timings, combos, or accuracy for more advanced AI decisions.

Essentially: Think of this as the “memory” of the player’s behavior for the AI to reference.*/

using System.Collections.Generic;
using UnityEngine;

public class PlayerModel : MonoBehaviour
{
    private List<string> playerMoveHistory = new List<string>();
    [SerializeField] private int maxHistory = 5;


    public void ClearHistory() => playerMoveHistory.Clear();

    public void RecordMove(string move)
    {
        playerMoveHistory.Add(move);
        if (playerMoveHistory.Count > maxHistory)
        {
            playerMoveHistory.RemoveAt(0);
        }
        Debug.Log($"Recorded move: {move} | Current history: {string.Join(", ", playerMoveHistory)}");
    }
    public List<string> GetLastNMoves(int n)
    {
        n = Mathf.Clamp(n, 0, playerMoveHistory.Count);
        int start = playerMoveHistory.Count - n;
        return playerMoveHistory.GetRange(start, n);
    }
}