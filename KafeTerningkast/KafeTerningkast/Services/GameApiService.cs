using System.Net;
using System.Net.Http.Json;
using KafeTerningkast.Models;

namespace KafeTerningkast.Services;

public class GameApiService
{
    private readonly HttpClient httpClient;

    public GameApiService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
    }

    public async Task<List<BoardGame>> GetAllGamesAsync()
    {
        return await httpClient.GetFromJsonAsync<List<BoardGame>>(
            "api/games") ?? new List<BoardGame>();
    }

    public async Task<BoardGame?> GetGameByIdAsync(int id)
    {
        using var response = await httpClient.GetAsync($"api/games/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<BoardGame>();
    }

    public async Task<BoardGame> AddGameAsync(BoardGame game)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "api/games", game);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<BoardGame>()
               ?? throw new InvalidOperationException(
                   "The API did not return the new game.");
    }

    public async Task UpdateGameAsync(int id, BoardGame game)
    {
        using var response = await httpClient.PutAsJsonAsync(
            $"api/games/{id}", game);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteGameAsync(int id)
    {
        using var response = await httpClient.DeleteAsync(
            $"api/games/{id}");

        response.EnsureSuccessStatusCode();
    }
}