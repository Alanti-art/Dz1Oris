using DotAndGame.Shared;

public class GameState
{
    private static readonly string[] palette =
    {
        "#E74C3C", "#3498DB", "#2ECC71", "#9B59B6", "#F39C12", "#1ABC9C"
    };

    private readonly List<Player> players = new();
    private readonly List<GamePoint> gamePoints = new();
    private readonly object _lock = new();

 
    public List<Player>? AddPlayer(Player player)
    {
        lock (_lock)
        {
            string? color = palette.FirstOrDefault(c => !players.Any(p => p.Color == c));
            if (color == null) return null;

            player.Color = color;
            players.Add(player);
            return players.ToList();
        }
    }

    public List<Player> RemovePlayer(string playerId)
    {
        lock (_lock)
        {
            Player? p = players.FirstOrDefault(x => x.Id == playerId);
            if (p != null) players.Remove(p);

          
            if (players.Count == 0)
            {
                gamePoints.Clear();
            }

            return players.ToList();
        }
    }

    public void AddPoint(GamePoint point)
    {
        lock (_lock)
        {
            gamePoints.Add(point);
        }
    }

    public List<GamePoint> GetPoints()
    {
        lock (_lock)
        {
            return gamePoints.ToList();
        }
    }

    public List<Player> GetPlayers()
    {
        lock (_lock)
        {
            return players.ToList();
        }
    }

    public static bool IsValidPoint(float x, float y)
    {
        return float.IsFinite(x)
            && float.IsFinite(y)
            && x >= 0f && x <= 1f
            && y >= 0f && y <= 1f;
    }
}