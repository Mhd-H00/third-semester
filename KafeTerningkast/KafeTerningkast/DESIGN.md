# Design Documentation – KafeTerningkast

## 1. Application Routes

The application is a board game café website made with Blazor.

| Route | Description |
|---|---|
| `/` | Home page |
| `/games` | Shows the board game library with search, filters and random selection |
| `/games/{id}` | Shows details about one game and allows changing its Dice Rating |
| `/gamenight` | Shows the selected games for Game Night |
| `/admin` | Allows adding, editing and deleting games |

## 2. REST API Routes

| Method | Route | Description |
|---|---|---|
| GET | `/api/games` | Returns all games |
| GET | `/api/games/{id}` | Returns one game |
| POST | `/api/games` | Adds a game |
| PUT | `/api/games/{id}` | Updates a game |
| DELETE | `/api/games/{id}` | Deletes a game |

The Blazor pages use `GameApiService` to communicate with the API.

## 3. Project Structure

- `Models/BoardGame.cs` contains information about a board game and validation rules.
- `Services/GameRepository.cs` stores the games in memory.
- `Services/GameApiService.cs` sends HTTP requests to the API.
- `Services/GameNightState.cs` manages the games selected for Game Night.
- `Components/Shared/GameCard.razor` shows one game in the library.
- `Components/Shared/DiceRating.razor` displays and changes the dice rating.
- `Components/Pages/Games.razor` shows the board game library.
- `Components/Pages/GameDetails.razor` shows details about one game.
- `Components/Pages/GameNight.razor` shows the selected games.
- `Components/Pages/Admin.razor` manages games through the REST API.


## 4. Component Diagram

This diagram shows how the components and services are connected.

```mermaid
flowchart TD
    App[App] --> Layout[MainLayout]
    Layout --> Nav[NavMenu]
    Layout --> Pages[Pages]

    Pages --> Games[Games Page]
    Pages --> Details[Game Details Page]
    Pages --> Night[Game Night Page]
    Pages --> Admin[Admin Page]

    Games --> Card[GameCard]
    Card --> Dice[DiceRating]
    Details --> Dice

    Games --> API[GameApiService]
    Details --> API
    Admin --> API

    Games --> State[GameNightState]
    Details --> State
    Night --> State
    Nav --> State

    API --> Endpoints[REST API]
    Endpoints --> Repository[GameRepository]
```

## 5. Data Flow Diagram

This diagram shows how the data moves when a user adds a board game through the Admin page.

```mermaid
flowchart TD
    User[User] --> Admin[Admin Page]
    Admin --> Validation[Form Validation]
    Validation --> Service[GameApiService]
    Service --> API[POST /api/games]
    API --> ServerValidation[API Validation]
    ServerValidation --> Repository[GameRepository]
    Repository --> Response[API Response]
    Response --> Service
    Service --> Admin
    Admin --> User
```

The Admin page sends game information to the API using GameApiService. The API checks the information before saving it in GameRepository. After saving, the Admin page loads the updated list of games.



## 6. Design Decisions

### Decision 1 – Reusable Components

I created GameCard and DiceRating as reusable Blazor components.

I chose this because I did not want to repeat the same code on different pages. GameCard is used to show information about a game, and DiceRating is used to show and change the rating.

This makes it easier to change the design later because I only need to update one component.

### Decision 2 – Separate API Service

I created GameApiService to handle HTTP requests.

I chose this because it keeps the API code separate from the Blazor pages. The pages can call methods like GetAllGamesAsync and UpdateGameAsync without writing HTTP requests themselves.

This makes the application easier to understand and maintain.

### Decision 3 – Scoped State for Game Night

I used GameNightState to manage the games selected for Game Night.

I chose a scoped service because the selected games should remain available when the user navigates between pages in the same Blazor Server session.

I also used an event to update the game counter in the navigation menu.

This makes the application more interactive without passing the same data between many components.

## 7. Modifiability and Limitations

The application is divided into models, services, pages and reusable components.

This makes it easier to change the user interface without changing the API logic.

If I want to use a database later, I can replace the in-memory storage with a database implementation.

There are also some limitations:

- The games are stored in memory, so changes disappear after restarting the server.
- The Game Night selection is not saved permanently.
- The API uses a configured localhost address, which may need changing on another computer.
- The Admin page does not have login or user permissions.
- The application was created for a school assignment, not for a real production website.

## 8. Possible Future Improvements

In the future, I could add a database to save games permanently.

I could also add user accounts, better error messages and more automated tests.

Another improvement would be making the API address work automatically without changing localhost settings.

## 9. Manual Testing Log

I tested the application manually in my browser to check that the main functions work correctly.

| Test | How I tested it | Expected result | Result |
|---|---|---|---|
| Game Library | Open `/games` | Board games are displayed |  checked |
| Search | Search for Chess | Chess appears in the results |  checked |
| Player filter | Select a player count | Only matching games appear |  checked |
| Roll the Dice | Click Roll the Dice | A random matching game is selected |  checked |
| Game Details | Open `/games/1` | Chess details are displayed |  checked |
| Invalid game ID | Open `/games/9999` | Game not found message appears |  checked |
| Dice Rating | Change the rating on a game | New rating is saved |  checked |
| Add to Game Night | Add a game | Game is added to the list |  checked |
| Duplicate game | Add the same game twice | No duplicate is added |  checked |
| Remove game | Remove a game from Game Night | Game disappears from the list |  checked |
| Navigation counter | Add or remove a game | Counter updates |  checked |
| Admin add | Add a valid game | New game appears |  checked |
| Admin edit | Edit an existing game | Changes are saved |  checked |
| Admin delete | Delete a game | Game disappears |  checked |
| Invalid rating | Enter rating 7 in Admin | Validation error appears |  checked |
| Invalid players | Set minimum players higher than maximum | Validation error appears |  checked |
| Mobile layout | View website at 375px width | Layout is usable without horizontal overflow |  checked |
| Desktop layout | View website at 1200px width | Layout is displayed correctly |  checked |

After I complete each test, I will change "Not checked" to "Passed" or "Failed". If a test fails, I will write what happened and fix the problem.

## 10. Automated Testing

I created a separate test project called `KafeTerningkast.Tests`.

I used xUnit for automated testing and bUnit for testing a Blazor component.

The tests check the GameRepository logic and other application functionality, including the DiceRating component.

I ran the tests using:

`dotnet test`

My latest test run showed:

- Total tests: 5
- Passed: 5
- Failed: 0

Automated tests help me check that the application still works when I change the code.

