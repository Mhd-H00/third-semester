# KafeTerningkast – Board Game Cafe

⚠️ Important: Localhost Configuration

<span style="color: red;"><strong>WARNING: The API currently uses a fixed localhost port (5067).</strong></span>

The project currently uses this API address:

http://localhost:5067/

This address is configured in appsettings.Development.json using GameApiBaseUrl.

Important: If the application starts on another port, the API might not work. To fix this, change GameApiBaseUrl in appsettings.Development.json to the address shown in the terminal.

For example, if the application starts on port 5180, change the setting to:

"GameApiBaseUrl": "http://localhost:5180/"

Restart the application after changing the configuration.

Build and Test

To build the whole solution:

dotnet build KafeTerningkast.sln

To run the automated tests:

dotnet test KafeTerningkast.sln

The solution includes the Blazor application and a separate test project using xUnit and bUnit.


## Assignment 1 – Game Library#

I started by creating a new Blazor Web App in JetBrains Rider.

First, I created a BoardGame model containing the information needed for each game. Then I created a GameRepository class and added eight board games.

After that, I registered the repository in Program.cs using dependency injection.

I also created a reusable GameCard component to display individual games and a Games page to display the complete collection.

I added search functionality using Blazor data binding and started implementing filtering and random game selection.

I separated the game data from the components because I wanted the code to be easier to understand and maintain.


## Assignment 2 – Dice Rating and Game Details

In Assignment 2, I worked on reusable components, communication between components, and navigation.

### DiceRating Component

I created a reusable component called `DiceRating.razor`. It displays a rating from 1 to 6.

The component uses three parameters:

- `Value` – the current rating.
- `ValueChanged` – sends a new rating to the parent component.
- `ReadOnly` – controls whether the user can change the rating.

I use this component in two places. In `GameCard.razor`, the rating is read-only. In `GameDetails.razor`, the user can click a number to change the displayed rating.

The component uses `EventCallback<int>` to send changes to its parent instead of changing the `Value` parameter directly.

### Game Details

I created a page with the route `/games/{Id:int}`.

When a user clicks **View Details**, the page finds the correct board game using its ID and displays its information.

If the ID does not exist, the page displays a message and a link back to the Game Library.

I used `NavigationManager` for the **Back to Game Library** button.

### Communication Between Components

I added an **Add to Game Night** button to `GameCard.razor`.

When the button is clicked, `GameCard` uses `EventCallback<BoardGame>` to send the selected game to `Games.razor`.

The parent component receives the game and displays a confirmation message.

For now, the button only displays a message. The selected games will be stored using shared state in Assignment 3.

### Navigation

I updated `NavMenu.razor` with three links:

- Home
- Game Library
- My Game Night

The links use `NavLink`, which highlights the active page.


## Assignment 3 – My Game Night and Shared State

In Assignment 3, I created a shared state service called GameNightState.

The service stores the games selected for Game Night. I registered it using AddScoped in Program.cs.

### Features

Users can add games from the Game Library and Game Details page.

The same game cannot be added twice.

Selected games appear on the My Game Night page.

Users can remove games from the list.

The navigation menu shows the number of selected games.

The count updates automatically when games are added or removed.

### State Management

I chose a scoped service because several components need access to the same selected games.

Another option would be to pass the selected games between components using parameters and EventCallback. This works well for communication between a parent and child, but it becomes harder when different pages need the same data.

A singleton service would share the same state across users on the server, which is not suitable for a personal Game Night list.

The scoped service is a better choice for this assignment because it keeps state within a user's Blazor circuit.

### Automatic Updates

I used an OnChange event in GameNightState.

When a game is added or removed, the service raises the event. NavMenu.razor listens for the event and refreshes the displayed count.

I also used IDisposable to unsubscribe from the event when the navigation component is disposed.

## Assignment 4 – REST API and Admin Page

In Assignment 4, I worked with REST API and HttpClient in Blazor.

I created API endpoints to get, add, update and delete board games. The API uses the GameRepository to store the games in memory.

### REST API

I tested the API in the browser and with PowerShell. I could get the games, add a test game, update it and delete it.

The API returns 404 if a game does not exist.

### HttpClient

I created `GameApiService.cs` to communicate with the API.

This service uses HttpClient and async methods to send requests.

I chose to keep the API calls in one service instead of writing them directly inside the pages. This makes the code easier to understand and maintain.

### Admin Page

I created an Admin page where I can manage the board games.

On this page, I can:

- See the list of games.
- Add a new game.
- Edit an existing game.
- Delete a game.

The Admin page uses GameApiService to send requests to the API.

I also updated the Game Library to load the games from the API, so changes made in the Admin page can appear in the Game Library.

### Validation

I added validation rules in `BoardGame.cs`.

The game name, category and description are required. The rating must be between 1 and 6, and the player numbers and playtime must be inside the allowed ranges.

I also used `IValidatableObject` to check that maximum players is not smaller than minimum players.

I added validation to the POST and PUT API endpoints, so invalid data should not be saved.

### Loading and Error Handling

I added a loading message while the application gets games from the API.

The application also shows a message if there are no games or if an API request fails.

For missing game IDs, the API returns 404 Not Found.

### Blazor Render Mode

My application uses Interactive Server render mode.

This means the components can respond to button clicks and user input without reloading the whole page. The interactive connection uses the server.

I used async methods for the HTTP requests so the application can wait for API responses without blocking the user interface.


### Limitations

The games are stored in memory, not in a database. This means changes are lost when the application restarts.

The API address is currently configured for local development. I still need to make sure it works when the project runs on another computer.

The project is made for learning, so the Admin page does not have user login or permissions yet.


## Assignment 5 – Design Documentation and Testing

In Assignment 5, I worked with software design documentation and testing.

I created a `DESIGN.md` file to explain how my Blazor application is structured.

The document includes the application routes, API endpoints, component diagram, data flow diagram, and three important design decisions. I also explained the limitations of my application and possible future improvements.

### Automated Testing

I created a separate test project called `KafeTerningkast.Tests`.

I used xUnit to test the C# logic and bUnit to test a Blazor component.

I ran the tests with:

`dotnet test`

My final result was:

- Total tests: 5
- Passed: 5
- Failed: 0

### Manual Testing

I tested the main functions in my browser, including searching, filtering, Dice Rating, Game Night and the Admin page.

I also checked how the website looks on mobile and desktop screen sizes.

All manual tests passed.

The full testing log and design documentation are available in `DESIGN.md`.