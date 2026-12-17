using KafeTerningkast.Models;

namespace KafeTerningkast.Services;


public class GameRepository
{
    private readonly List<BoardGame> games = new()
    {

        new BoardGame
        {
            Id = 1,
            Name = "Chess",
            MinPlayers = 2,
            MaxPlayers = 2,
            PlayTimeMinutes = 30,
            Category = "Strategy",
            Rating = 5,
            Description = "A class strategy game for two players."
        },



        new BoardGame
        {

            Id = 2,
            Name = "Monopoly",
            MinPlayers = 2,
            MaxPlayers = 6,
            PlayTimeMinutes = 90,
            Category = "Family",
            Rating = 4,
            Description = " Trading game where players can buy, sell, to become wealthier."

        },
        
        
        new BoardGame
        {
            Id = 3,
            Name = "Catan",
            MinPlayers = 3,
            MaxPlayers = 4,
            PlayTimeMinutes = 60,
            Category = "Strategy",
            Rating = 6,
            Description = "Players collect resources, trading, and build settelments to earn points."
        },
        
        new BoardGame
        {
            Id = 4,
            Name = "Uno",
            MinPlayers = 2,
            MaxPlayers = 10,
            PlayTimeMinutes = 20,
            Category = "Card",
            Rating = 5,
            Description = "A fun card game where players match colors and numbers and try get ride of all their cards first."
        },
        
        new BoardGame
        {
            Id = 5,
            Name = "Carcassonne",
            MinPlayers = 2,
            MaxPlayers = 5,
            PlayTimeMinutes = 35,
            Category = "Tile Placement",
            Rating = 5,
            Description = "Players place tiles to build cities, roads, and fields while earning points."
        },
        
        new BoardGame
        {
            Id = 6,
            Name = "Pandemic",
            MinPlayers = 2,
            MaxPlayers = 4,
            PlayTimeMinutes = 45,
            Category = "Cooperative",
            Rating = 6,
            Description = "Players work together to stop the spread of diseases and save the world."
        },
        
        new BoardGame
        {
            Id = 7,
            Name = "Ticket to Ride",
            MinPlayers = 2,
            MaxPlayers = 5,
            PlayTimeMinutes = 45,
            Category = "Strategy",
            Rating = 6,
            Description = "Players collect train cards and build railway routes between cities to earn points."
        },
        
        new BoardGame
        {
            Id = 8,
            Name = "Azul",
            MinPlayers = 2,
            MaxPlayers = 4,
            PlayTimeMinutes = 30,
            Category = "Abstract Strategy",
            Rating = 5,
            Description = "Players select colorful tiles and arrange them into patterns to score points."
        }
        

    };
    

    public List<BoardGame> GetAllGames()
    {

        return games;
    }
    
    
    public BoardGame? GetGameById(int id)
    {
        return games.FirstOrDefault(game => game.Id == id);
    }

    public BoardGame AddGame(BoardGame game)
    {
        game.Id = games.Count == 0
            ? 1
            : games.Max(g => g.Id) + 1;

        games.Add(game);

        return game;
    }

    public bool UpdateGame(int id, BoardGame updatedGame)
    {
        var existingGame = GetGameById(id);

        if (existingGame == null)
        {
            return false;
        }

        existingGame.Name = updatedGame.Name;
        existingGame.MinPlayers = updatedGame.MinPlayers;
        existingGame.MaxPlayers = updatedGame.MaxPlayers;
        existingGame.PlayTimeMinutes = updatedGame.PlayTimeMinutes;
        existingGame.Category = updatedGame.Category;
        existingGame.Rating = updatedGame.Rating;
        existingGame.Description = updatedGame.Description;

        return true;
    }

    public bool DeleteGame(int id)
    {
        var game = GetGameById(id);

        if (game == null)
        {
            return false;
        }

        games.Remove(game);

        return true;
    }


}

