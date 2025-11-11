namespace GameLife;

class Program
{
    private const string APP_NAME = "GAME LIFE";
    private const string INVALID_INPUT = "Invalid input! Try again...";
    private const string SOMETHING_WENT_WRONG = "Something went wrong! Try again...";
    
    private static AppState appState = AppState.Menu;
    private static GameParameters gameParameters = new GameParameters();
    private static char[,]? map = null;
    private static bool startedGame = false;
    private static int waitTime = 500;

    private static int cursorPosY = 1;
    private static int cursorPosX = 1;

    private static char emptyChar = ' ';
    private static char filledChar = '#';

    private static int generation = 0;

    private static (int x, int y)[] checkingDirections =
    [
        (-1, -1), ( 0, -1), ( 1, -1),
        (-1,  0),           ( 1,  0),
        (-1,  1), ( 0,  1), ( 1,  1),
    ];
        
    private static void Main(string[] args)
    {
        Console.Title = APP_NAME;
        Console.Clear();

        bool appOpened = true;

        while (appOpened)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            var generationInfo = startedGame ? $": generation {generation}" : string.Empty;
            Console.WriteLine(APP_NAME + generationInfo);
            Console.ResetColor();

            switch (appState)
            {
                case AppState.Menu: MenuCycle(); break;
                case AppState.Settings: SettingsCycle(); break;
                case AppState.Game: GameCycle(); break;
            }

            Console.Clear();
        }
    }

    private static void MenuCycle()
    {
        Console.WriteLine("Press ENTER or E for start\nPress BACKSPACE or R for settings\nPress ESCAPE for exit");
        var userInput = Console.ReadKey(intercept: true);

        switch (userInput.Key)
        {
            case ConsoleKey.E:
            case ConsoleKey.Enter:
                appState = AppState.Game;
                break;
            case ConsoleKey.R:
            case ConsoleKey.Backspace:
                appState = AppState.Settings;
                break;
            case ConsoleKey.Escape:
                Console.Clear();
                Environment.Exit(0);
                break;
        }
    }

    private static void SettingsCycle()
    {
        Console.WriteLine
        (
            "Choose parameter:" +
            $"\n1 - Map width (current: {gameParameters.MapWidht})" +
            $"\n2 - Map height (current: {gameParameters.MapHeight})" +
            $"\n3 - Cells around for new cell spawn (current: {gameParameters.CellsAroundToSpawn})" +
            $"\n4 - Cells around for cell live (Minimal) (current: {gameParameters.CellsAroundToLiveMin})" +
            $"\n5 - Cells around for cell live (Maximal) (current: {gameParameters.CellsAroundToLiveMax})" +
            "\n6 - Exit settings"
        );
        Console.Write("Your choose: ");
        var userInput = Console.ReadLine() ?? string.Empty;
        bool canParse = int.TryParse(userInput, out int userInputNum);

        if (!canParse || userInputNum < 1 || userInputNum > 6)
        {
            Console.WriteLine(INVALID_INPUT);
            Console.ReadKey();
            return;
        }
        else
        {
            if (userInputNum == 6)
            {
                appState = AppState.Menu;
                return;
            }

            Console.Write("Enter the value: ");
            var userInputValue = Console.ReadLine() ?? string.Empty;
            bool canParseValue = int.TryParse(userInputValue, out int userInputValueNum);

            if (!canParseValue)
            {
                Console.WriteLine(INVALID_INPUT);
                Console.ReadKey();
                return;
            }

            bool canChangeParameter = gameParameters.ChangeParameter((ParameterType)(userInputNum - 1), userInputValueNum);

            if (!canChangeParameter)
            {
                Console.WriteLine(SOMETHING_WENT_WRONG);
                Console.ReadKey();
            }
        }
    }

    private static void GameCycle()
    {
        if (map == null)
        {
            map = CreateMap();
        }

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                Console.Write($"[{map[y, x]}]");
            }
            Console.WriteLine();
        }

        if (!startedGame)
        {
            Console.WriteLine
            (
                "\nUse WASD or ARROWS for move cursor" +
                "\nPress ENTER for E to spawn or remove cell on cursor position" +
                "\nPress SPACE or Q for start the game" +
                "\nPress BACKSPACE or C for clear map" +
                "\nPress ESCAPE for quit to the menu"
            );

            Console.SetCursorPosition(cursorPosX, cursorPosY);
            ConsoleKeyInfo userInput = Console.ReadKey(intercept: true);

            switch (userInput.Key)
            {
                case ConsoleKey.W:
                case ConsoleKey.UpArrow:
                    if ((cursorPosY - 1) > 0)
                    {
                        cursorPosY -= 1;
                    }
                    break;
                case ConsoleKey.S:
                case ConsoleKey.DownArrow:
                    if ((cursorPosY + 1) < map.GetLength(0) + 1)
                    {
                        cursorPosY += 1;
                    }
                    break;
                case ConsoleKey.A:
                case ConsoleKey.LeftArrow:
                    if ((cursorPosX - 3) > 0)
                    {
                        cursorPosX -= 3;
                    }
                    break;
                case ConsoleKey.D:
                case ConsoleKey.RightArrow:
                    if ((cursorPosX + 3) < map.GetLength(0) * 3)
                    {
                        cursorPosX += 3;
                    }
                    break;
                case ConsoleKey.E:
                case ConsoleKey.Enter:
                    int x = cursorPosX / 3;
                    int y = cursorPosY - 1;

                    switch (map[y, x])
                    {
                        case var _ when map[y, x] == emptyChar: map[y, x] = filledChar; break;
                        case var _ when map[y, x] == filledChar: map[y, x] = emptyChar; break;
                    }

                    break;
                case ConsoleKey.Spacebar:
                case ConsoleKey.Q:
                    startedGame = true;
                    break;
                case ConsoleKey.Backspace:
                case ConsoleKey.C:
                    generation = 0;
                    map = CreateMap();
                    break;
                case ConsoleKey.Escape:
                    appState = AppState.Menu;
                    break;
            }
        }
        else
        {
            Console.CursorVisible = false;
            var tmpMap = CreateMap();

            if (Console.KeyAvailable)
            {
                var key = Console.ReadKey(intercept: true);

                if (key.Key == ConsoleKey.Escape)
                {
                    startedGame = false;
                    Console.CursorVisible = true;
                    return;
                }
            }

            for (int y = 0; y < map.GetLength(0); y++)
            {
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    CheckCell(x, y, ref tmpMap);
                }
            }

            Console.WriteLine("\nPress ESCAPE for stop the game");

            map = tmpMap;
            Thread.Sleep(waitTime);
            generation++;
        }
    }

    private static void CheckCell(int x, int y, ref char[,] tmpMap)
    {
        if (map == null)
        {
            map = CreateMap();
        }

        int cellsAround = 0;

        foreach (var dir in checkingDirections)
        {
            int posY = y + dir.y;
            int posX = x + dir.x;

            try
            {
                if (map[posY, posX] == filledChar)
                {
                    cellsAround++;
                }
            }
            catch (Exception)
            {
                continue;
            }
        }

        bool isAlive = map[y, x] == filledChar;

        if (isAlive)
        {
            if (cellsAround > gameParameters.CellsAroundToLiveMax)
            {
                tmpMap[y, x] = emptyChar;
            }
            else if (cellsAround < gameParameters.CellsAroundToLiveMin)
            {
                tmpMap[y, x] = emptyChar;
            }
            else
            {
                tmpMap[y, x] = filledChar;
            }
        }
        else
        {
            if (cellsAround == gameParameters.CellsAroundToSpawn)
            {
                tmpMap[y, x] = filledChar;
            }
            else
            {
                tmpMap[y, x] = emptyChar;
            }
        }
    }
    
    private static char[,] CreateMap()
    {
        var map = new char[gameParameters.MapHeight, gameParameters.MapWidht];

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                map[y, x] = ' ';
            }
        }

        return map;
    }
}
