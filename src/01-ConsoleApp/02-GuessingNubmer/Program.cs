
Random random = new Random();

// This outer loop allows the user to play again
while (true)
{
    // --- Start a New Game ---
    // Pick a new secret number from 1 to 100
    int secretNumber = random.Next(1, 101); // 101 is exclusive
    int guessCount = 0;

    Console.WriteLine("---------------------------------");
    Console.WriteLine("I'm thinking of a number (1-100)...");
    Console.WriteLine("---------------------------------");

    // This inner loop handles the guessing for a single game
    while (true)
    {
        // --- Step 1: Get and Parse User Input ---
        Console.Write("Enter your guess: ");
        string input = Console.ReadLine();

        int userGuess  = 0 ;
        try
        {
             userGuess = int.Parse(input);
        }
        catch (Exception)
        {
            Console.WriteLine("Error");
            continue;
        }      


        // --- Step 2: Process the Guess ---
        guessCount++; // Increment the guess counter

        if (userGuess > secretNumber)
        {
            Console.WriteLine("Too high! Try again.");
        }
        else if (userGuess < secretNumber)
        {
            Console.WriteLine("Too low! Try again.");
        }
        else
        {
            // Correct!
            Console.WriteLine($"CORRECT! You got it in {guessCount} guesses!");
            break; // Exit the inner "guessing" loop
        }
    } // End of inner guessing loop

    // --- Step 3: Ask to Play Again ---
    Console.Write("Play again? (Y/N): ");
    // Use ReadKey() to capture a single key press without needing 'Enter'.
    // The 'true' parameter prevents the key from being echoed to the console.
  
    var playAgainInput = Console.ReadKey(true);

    // Add a newline manually since ReadKey doesn't move the cursor down.
    Console.WriteLine();

    // If the user presses any key other than 'Y' (case-insensitive),
    // we break the outer loop to end the program.
    if (playAgainInput.Key != ConsoleKey.Y)
    {
        break; // Exit the outer "play again" loop
    }

} // End of outer play again loop

Console.WriteLine("Thanks for playing!");
