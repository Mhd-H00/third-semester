using KafeTerningkast.Services;
using KafeTerningkast.Models;
using Xunit;

namespace KafeTerningkast.Tests;

public class GameRepositoryTests
{
    [Fact]
    public void RepositoryShouldHaveEightGames()
    {
        var repository = new GameRepository();

        var games = repository.GetAllGames();

        Assert.Equal(8, games.Count);
    }

    [Fact]
    public void RepositoryShouldFindGameById()
    {
        var repository = new GameRepository();

        var game = repository.GetGameById(1);

        Assert.NotNull(game);
        Assert.Equal("Chess", game.Name);
    }

    [Fact]
    public void RepositoryShouldReturnNullForMissingGame()
    {
        var repository = new GameRepository();

        var game = repository.GetGameById(9999);

        Assert.Null(game);
    }
    
    [Fact]

    public void RepositoryShouldAddGame()
    {

        var repository = new GameRepository();

        var game = new BoardGame
        {

            Name = "Test Game",
            MinPlayers = 2,
            MaxPlayers = 4,
            Rating = 5

        };
        
        repository.AddGame(game);
        
        Assert.Equal(9, repository.GetAllGames().Count);

    }
}