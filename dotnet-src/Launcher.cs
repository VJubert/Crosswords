namespace Crosswords;

public class Launcher
{
    public static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: dotnet run [gridimage|wordfilter]");
            Console.WriteLine("  gridimage  - Launch GridImage tool");
            Console.WriteLine("  wordfilter - Launch WordFilter tool");
            return;
        }

        string command = args[0].ToLowerInvariant();

        switch (command)
        {
            case "gridimage":
                Console.WriteLine("Launching GridImage...");
                GridImage.Launch();
                break;
            case "wordfilter":
                Console.WriteLine("Launching WordFilter...");
                WordFilter.Launch();
                break;
            default:
                Console.WriteLine($"Unknown command: {command}");
                Console.WriteLine("Usage: dotnet run [gridimage|wordfilter]");
                break;
        }
    }
}