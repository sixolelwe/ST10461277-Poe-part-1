namespace CybersecurityAwarenessBot.Services;

public class QuizService
{
    private readonly AudioService _audioService;
    private int _score = 0;
    private int _questionsAnswered = 0;

    public QuizService(AudioService audioService)
    {
        _audioService = audioService;
    }

    public void RunQuiz()
    {
        _score = 0;
        _questionsAnswered = 0;

        ConsoleStyler.DrawDivider();
        ConsoleStyler.WriteBotLine("Welcome to the Cybersecurity Quiz! Answer 5 questions to test your knowledge.");
        ConsoleStyler.DrawDivider();

        var questions = new[]
        {
            new QuizQuestion("What should you NEVER do when receiving a suspicious email?", 
                new[] { "a) Click on links", "b) Enter your password", "c) Download attachments", "d) All of the above" }, 
                "d"),
            
            new QuizQuestion("How long should a strong password typically be?", 
                new[] { "a) At least 6 characters", "b) At least 12 characters", "c) 8 characters", "d) Doesn't matter" }, 
                "b"),
            
            new QuizQuestion("What is two-factor authentication (2FA)?", 
                new[] { "a) Using two passwords", "b) Something you know + something you have", "c) Two different apps", "d) Using two devices" }, 
                "b"),
            
            new QuizQuestion("Which of these is a phishing red flag?", 
                new[] { "a) Urgent requests for personal info", "b) Generic greetings", "c) Suspicious links", "d) All of the above" }, 
                "d"),
            
            new QuizQuestion("What should you do before clicking a link in an email?", 
                new[] { "a) Just click it", "b) Hover over to check the URL", "c) Ask a friend", "d) Nothing, it's safe" }, 
                "b")
        };

        foreach (var (index, question) in questions.Select((q, i) => (i + 1, q)))
        {
            AskQuestion(question, index, questions.Length);
        }

        DisplayQuizResults();
    }

    private void AskQuestion(QuizQuestion question, int questionNumber, int totalQuestions)
    {
        ConsoleStyler.WriteBotLine($"\nQuestion {questionNumber}/{totalQuestions}: {question.Text}");
        _audioService.SpeakResponse($"Question {questionNumber}. {question.Text}");

        foreach (var option in question.Options)
        {
            ConsoleStyler.WriteBotLine(option);
        }

        ConsoleStyler.DrawDivider();
        ConsoleStyler.WritePrompt("Your answer (a/b/c/d): ");
        var answer = Console.ReadLine()?.Trim().ToLowerInvariant();

        if (answer == question.CorrectAnswer)
        {
            ConsoleStyler.WriteBotLine("✓ Correct!");
            _audioService.SpeakResponse("Correct!");
            _score++;
        }
        else
        {
            ConsoleStyler.WriteWarning($"✗ Incorrect. The correct answer is {question.CorrectAnswer.ToUpper()}.");
            _audioService.SpeakResponse($"Incorrect. The correct answer is {question.CorrectAnswer}.");
        }

        _questionsAnswered++;
    }

    private void DisplayQuizResults()
    {
        ConsoleStyler.DrawDivider();
        var percentage = (_score * 100) / _questionsAnswered;
        ConsoleStyler.WriteBotLine($"Quiz Complete! You scored {_score}/{_questionsAnswered} ({percentage}%)");
        _audioService.SpeakResponse($"You scored {_score} out of {_questionsAnswered}. That's {percentage} percent.");

        var feedback = percentage switch
        {
            >= 80 => "Excellent! You have strong cybersecurity knowledge.",
            >= 60 => "Good! Keep learning to improve your security awareness.",
            _ => "Keep studying! Cybersecurity is important for your safety."
        };

        ConsoleStyler.WriteBotLine(feedback);
        _audioService.SpeakResponse(feedback);
        ConsoleStyler.DrawDivider();
    }

    private record QuizQuestion(string Text, string[] Options, string CorrectAnswer);
}
