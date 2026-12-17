## Reflection on AI Use

      ### It is important to highlight that AI has been used extensively throughout the project—for everything from generating and understanding code and explaining concepts.
      At the same time, i am mindful that a developer must understand the code being produced.
      part of the project’s objective was to emulate the way professional developers work by leveraging available tools.

### How I Used AI

During this assignment, I used ChatGPT as a learning tool to help me understand Blazor and C#.

I mainly used AI when I needed an explanation of something I didn't understand or when I had problems with my code.

For example, when I created the GameRepository class, I made mistakes with commas, curly brackets, and semicolons. I asked ChatGPT to explain the errors and show me how to correct them.

I also used AI to understand how Blazor components communicate, how dependency injection works, and how to use @bind for searching.

### What AI Helped Me With

AI helped me understand the project requirements and organize the work into smaller steps.

It also provided code examples, suggested board game descriptions, and helped me troubleshoot errors in Rider.

One useful example was learning why Games.razor and GameCard.razor should have different responsibilities.

### How AI Influenced My Solution

Using AI helped me understand how to structure the project into models, services, pages, and reusable components.

Instead of keeping all the code in one Razor file, I created separate classes and components for different responsibilities.

### What I Did Myself

I created the new Blazor project in JetBrains Rider and worked through the implementation step by step.

I added the board games, worked on the Razor components, ran the application, and used Git to save my progress.

I also reviewed the explanations and made changes to the code while learning how the application works.

### Challenges and Limitations

One challenge was that some of the code examples did not work immediately when I added them to my project.

I had to correct syntax mistakes and check that the files were placed in the correct folders.

AI was useful for explaining the problems, but I still needed to test the code in Rider and understand what the changes did.

### Final Reflection

AI has been helpful while learning Blazor, especially when I was unsure about C# syntax and component structure.

However, I understand that AI-generated suggestions are not always correct. I need to review the code, test the application, and make sure I can explain the solution myself.


### AI Reflection – Assignment 2

I used ChatGPT as a learning tool while working on Assignment 2.

I asked for help understanding Blazor components, parameters, EventCallback, and navigation. ChatGPT explained how a child component can send information to its parent.

I also used ChatGPT when I had errors in my code. For example, I wrote get; get; instead of get; set; and used Await instead of await. ChatGPT helped me find these mistakes and understand how to correct them.

I asked where to place the Add to Game Night button and how to connect it to the Game Library page.

I also used AI to understand how to test invalid game IDs, unknown URLs, and values outside the allowed rating range.

I wrote and tested the code in JetBrains Rider. I checked the application in my browser to see whether the features worked.

AI was useful for explaining the steps and helping me understand errors. I still needed to make the changes myself and test the application.


## AI Reflection – Assignment 3

I used ChatGPT to help me understand shared state in Blazor.

ChatGPT explained how to create a scoped service and why I could use it to share selected games between different pages.

I also asked for help connecting the Add to Game Night buttons to the service and preventing the same game from being added twice.

While working on the navigation menu, I had problems with the placement of braces and methods. ChatGPT helped me correct the `OnInitialized`, `HandleStateChanged`, and `Dispose` methods.

I also used AI to improve the layout of the game cards so that the buttons appear at the bottom, even when the descriptions have different lengths.

I made the changes in JetBrains Rider and tested the application myself.

AI helped me understand the code and fix errors, but I was responsible for checking that the application worked.


## AI Reflection – Assignment 4

In Assignment 4, I used ChatGPT to help me understand REST API, HttpClient and how to connect the API to my Blazor application.

I asked ChatGPT to explain how GET, POST, PUT and DELETE work. I also got help creating the API endpoints in Program.cs.

At first, my API showed a Not Found page. The problem was that I placed `app.Run()` before the API endpoints. ChatGPT helped me understand that `app.Run()` should be at the bottom of Program.cs.

I tested the API in my browser and used PowerShell to add, update and delete a test game.

I also used ChatGPT to help me create GameApiService and the Admin page. This helped me understand why it is better to keep HTTP requests in a service instead of inside the components.

I got help adding validation rules and checking the code when Rider showed errors. Sometimes I had to undo changes and add the code step by step because changing too much code at once was confusing.

One challenge was the HTTPS warning and the localhost address. I learned that a project can run locally but still need some configuration before it works on another computer.

I made the changes in JetBrains Rider and tested the application myself.

AI was helpful when I got errors and when I needed explanations. I also learned that I should check the code and test it, because AI suggestions do not always work correctly the first time.


## AI Reflection – Assignment 5

In Assignment 5, I used ChatGPT to help me understand automated testing and software design documentation.

I got help creating a separate test project using xUnit and installing bUnit for Blazor component testing.

At first, I had problems with the test project folder because it was in the wrong place. I used PowerShell commands to move the folder and connect it to my solution.

I also had errors when writing the DiceRating test. ChatGPT helped me understand how to use `BunitContext`, `[Fact]` and `Assert.Equal`.

Another problem was that one test was not running because I forgot to add `[Fact]`. After fixing this, all five tests passed.

I used ChatGPT to help me write the component diagram, data flow diagram and explain my design decisions in simple English.

I tested the application manually and checked the results myself.

AI helped me understand the steps and fix errors, but I still needed to write, run and check the code in JetBrains Rider.
