using UnityEngine;

public sealed class MatchDirector : MonoBehaviour
{
    public enum MatchState { Active, PlayerEliminated, Victory }

    public MatchState State { get; private set; } = MatchState.Active;
    public float MatchTime { get; private set; }
    public int RemainingOpponents { get; private set; }

    private PlayerVitals player;
    private ArenaBotAI[] opponents;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerVitals>();
        opponents = FindObjectsByType<ArenaBotAI>(FindObjectsSortMode.None);
        RemainingOpponents = opponents.Length;
    }

    private void Update()
    {
        if (State != MatchState.Active) return;
        MatchTime += Time.deltaTime;

        if (player != null && player.IsEliminated)
        {
            State = MatchState.PlayerEliminated;
            return;
        }

        int remaining = 0;
        foreach (ArenaBotAI opponent in opponents)
            if (opponent != null && !opponent.IsEliminated) remaining++;
        RemainingOpponents = remaining;

        if (opponents.Length > 0 && remaining == 0)
            State = MatchState.Victory;
    }
}
