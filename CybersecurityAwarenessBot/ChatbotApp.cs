using CybersecurityAwarenessBot.Services;

namespace CybersecurityAwarenessBot;

public class ChatbotApp
{
    private readonly AudioService _audioService = new();
    private readonly AsciiArtService _asciiArtService = new();
    private readonly ResponseService _responseService = new();
    private readonly QuizService _quizService;
    private readonly RiskAssessmentService _riskAssessmentService;
    private readonly TipsService _tipsService;
    private readonly UserStatisticsService _statisticsService = new();

    public ChatbotApp()
    {
        _quizService = new QuizService(_audioService);
        _riskAssessmentService = new RiskAssessmentService(_audioService);
        _tipsService = new TipsService(_audioService);
    }

    public void Run()
    {
        Console.Title = "Cybersecurity Awareness Assistant";
        ConsoleStyler.ShowHeader(_asciiArtService.LoadHeaderArt());

        _audioService.PlayGreeting();

        var userName = PromptForName();

        ConsoleStyler.WriteBotLine($"Welcome, {userName}! I am your Cybersecurity Awareness Assistant.");
        _audioService.SpeakResponse($"Welcome, {userName}! I am your Cybersecurity Awareness Assistant.");
        
        ConsoleStyler.WriteBotLine("I can help you learn about cybersecurity, test your knowledge, and assess your security posture.");
        ConsoleStyler.WriteBotLine("Type 'help' for all topics, 'quiz' for a knowledge test, 'assess' for a risk assessment, or 'tip' for a security tip.");
        ConsoleStyler.WriteBotLine("Type 'stats' to see your progress, or 'exit' to quit.");
        ConsoleStyler.DrawDivider();

        while (true)
        {
            ConsoleStyler.WritePrompt($"{userName}> ");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                ConsoleStyler.WriteWarning("I didn't quite understand that. Please enter a question.");
                continue;
            }

            var normalized = input.Trim().ToLowerInvariant();

            if (IsExitCommand(normalized))
            {
                var goodbyeMessage = $"Goodbye, {userName}. Stay cyber safe.";
                ConsoleStyler.WriteBotLine(goodbyeMessage);
                _audioService.SpeakResponse(goodbyeMessage);
                break;
            }

            // Handle special commands
            switch (normalized)
            {
                case "quiz":
                    _quizService.RunQuiz();
                    _statisticsService.RecordQuizCompletion();
                    break;

                case "assess":
                    _riskAssessmentService.RunRiskAssessment();
                    _statisticsService.RecordAssessmentCompletion();
                    break;

                case "tip":
                    _tipsService.DisplayRandomTip();
                    break;

                case "stats":
                    _statisticsService.DisplayStatistics();
                    break;

                case "menu":
                    DisplayMainMenu();
                    break;

                default:
                    var response = _responseService.GetResponse(input, userName);
                    ConsoleStyler.WriteBotLine(response);
                    _audioService.SpeakResponse(response);
                    _statisticsService.RecordQuestion();
                    break;
            }
        }
    }

    private void DisplayMainMenu()
    {
        ConsoleStyler.DrawDivider();
        ConsoleStyler.WriteBotLine("Main Menu - Available Commands:");
        ConsoleStyler.WriteBotLine("  'quiz'     - Take a cybersecurity knowledge quiz (5 questions)");
        ConsoleStyler.WriteBotLine("  'assess'   - Run a security risk assessment");
        ConsoleStyler.WriteBotLine("  'tip'      - Get a random security tip");
        ConsoleStyler.WriteBotLine("  'stats'    - View your learning statistics");
        ConsoleStyler.WriteBotLine("  'help'     - List all security topics you can ask about");
        ConsoleStyler.WriteBotLine("  'menu'     - Show this menu again");
        ConsoleStyler.WriteBotLine("  'exit'     - Exit the application");
        ConsoleStyler.WriteBotLine("\nYou can also ask questions about any cybersecurity topic!");
        ConsoleStyler.DrawDivider();
    }

    private static string PromptForName()
    {
        while (true)
        {
            ConsoleStyler.WritePrompt("Please enter your name: ");
            var name = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(name))
            {
                return name;
            }

            ConsoleStyler.WriteWarning("Name cannot be empty. Try again.");
        }
    }

    private static bool IsExitCommand(string input)
    {
        return input is "exit" or "quit" or "bye";
    }
}