using System.ComponentModel.DataAnnotations;
using KafeTerningkast.Components;
using KafeTerningkast.Models;
using KafeTerningkast.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<GameRepository>();
builder.Services.AddScoped<GameNightState>();

builder.Services.AddHttpClient<GameApiService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["GameApiBaseUrl"]
        ?? "http://localhost:5067/");
});




builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();



app.MapGet("/api/games", (GameRepository repository) =>
{
    return Results.Ok(repository.GetAllGames());
});

app.MapGet("/api/games/{id:int}", (int id, GameRepository repository) =>
{
    var game = repository.GetGameById(id);

    return game == null
        ? Results.NotFound()
        : Results.Ok(game);
});

app.MapPost("/api/games", (BoardGame game, GameRepository repository) =>
{
    var validationResults = new List<ValidationResult>();

    bool isValid = Validator.TryValidateObject(
        game,
        new ValidationContext(game),
        validationResults,
        validateAllProperties: true);

    if (!isValid)
    {
        return Results.BadRequest(
            validationResults.Select(result => result.ErrorMessage));
    }

    var newGame = repository.AddGame(game);

    return Results.Created($"/api/games/{newGame.Id}", newGame);
});

app.MapPut("/api/games/{id:int}", (int id, BoardGame game, GameRepository repository) =>
{
    var existingGame = repository.GetGameById(id);

    if (existingGame == null)
    {
        return Results.NotFound();
    }

    var validationResults = new List<ValidationResult>();

    bool isValid = Validator.TryValidateObject(
        game,
        new ValidationContext(game),
        validationResults,
        validateAllProperties: true);

    if (!isValid)
    {
        return Results.BadRequest(
            validationResults.Select(result => result.ErrorMessage));
    }

    repository.UpdateGame(id, game);

    return Results.NoContent();
});

app.MapDelete("/api/games/{id:int}", (int id, GameRepository repository) =>
{
    bool deleted = repository.DeleteGame(id);

    return deleted
        ? Results.NoContent()
        : Results.NotFound();
});

app.Run();