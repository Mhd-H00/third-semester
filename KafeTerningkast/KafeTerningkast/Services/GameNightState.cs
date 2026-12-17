using KafeTerningkast.Models;

namespace KafeTerningkast.Services;

public class GameNightState
{
    private readonly List<BoardGame> selectedGames = new();

    public event Action? OnChange;

    public IReadOnlyList<BoardGame> SelectedGames => selectedGames;

    public int GameCount => selectedGames.Count;

    public bool AddGame(BoardGame game)
    {
        if (selectedGames.Any(g => g.Id == game.Id))
        {
            return false;
        }

        selectedGames.Add(game);
        NotifyStateChanged();
        return true;
    }

    public bool RemoveGame(int gameId)
    {
        var game = selectedGames.FirstOrDefault(g => g.Id == gameId);

        if (game == null)
        {
            return false;
        }

        selectedGames.Remove(game);
        NotifyStateChanged();
        return true;
    }

    public bool ContainsGame(int gameId)
    {
        return selectedGames.Any(g => g.Id == gameId);
    }

    private void NotifyStateChanged()
    {
        OnChange?.Invoke();
    }
}