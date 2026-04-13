namespace CybersecurityAwarenessBot.Services;

public class RiskAssessmentService
{
    private readonly AudioService _audioService;

    public RiskAssessmentService(AudioService audioService)
    {
        _audioService = audioService;
    }

    public void RunRiskAssessment()
    {
        ConsoleStyler.DrawDivider();
        ConsoleStyler.WriteBotLine("Security Risk Assessment - Answer the following questions with yes or no:");
        ConsoleStyler.DrawDivider();

        int riskScore = 0;
        int totalQuestions = 10;

        var assessments = new[]
        {
            ("Do you use unique passwords for each online account?", true),
            ("Do you have multi-factor authentication (MFA) enabled on important accounts?", true),
            ("Do you update your software and OS regularly?", true),
            ("Have you ever shared your password with anyone?", false),
            ("Do you click on links in emails without verifying the sender?", false),
            ("Do you use a password manager?", true),
            ("Do you back up your important files regularly?", true),
            ("Do you check email sender addresses carefully before responding to requests?", true),
            ("Have you been a victim of a phishing or scam attempt?", false),
            ("Do you use public Wi-Fi without a VPN?", false)
        };

        foreach (var (index, (question, isPositive)) in assessments.Select((a, i) => (i + 1, a)))
        {
            var response = AskYesNoQuestion($"Q{index}: {question}");
            
            // Score based on answers (positive answers are better unless marked as negative)
            if ((response && isPositive) || (!response && !isPositive))
            {
                riskScore += 10;
            }
        }

        DisplayRiskAssessmentResults(riskScore);
    }

    private bool AskYesNoQuestion(string question)
    {
        ConsoleStyler.WriteBotLine(question);
        _audioService.SpeakResponse(question);
        
        while (true)
        {
            ConsoleStyler.WritePrompt("(yes/no): ");
            var answer = Console.ReadLine()?.Trim().ToLowerInvariant();
            
            if (answer is "yes" or "y")
                return true;
            if (answer is "no" or "n")
                return false;
            
            ConsoleStyler.WriteWarning("Please enter 'yes' or 'no'");
        }
    }

    private void DisplayRiskAssessmentResults(int score)
    {
        ConsoleStyler.DrawDivider();
        ConsoleStyler.WriteBotLine($"Your Security Risk Score: {score}/100");
        _audioService.SpeakResponse($"Your security risk score is {score} out of 100.");

        var (level, recommendations) = score switch
        {
            >= 80 => ("🟢 LOW RISK", new[]
            {
                "Excellent! You're practicing strong security habits.",
                "Continue monitoring your accounts for suspicious activity.",
                "Stay updated with the latest security best practices."
            }),
            >= 60 => ("🟡 MODERATE RISK", new[]
            {
                "You're doing well but have room for improvement.",
                "Consider enabling MFA on more accounts.",
                "Review your current passwords and update weak ones."
            }),
            >= 40 => ("🔴 HIGH RISK", new[]
            {
                "You need to improve your security practices immediately.",
                "Enable multi-factor authentication on all important accounts.",
                "Create unique, strong passwords for each service."
            }),
            _ => ("🔴 CRITICAL RISK", new[]
            {
                "Your security posture needs urgent attention.",
                "Change all passwords immediately.",
                "Enable MFA, use a password manager, and update all software."
            })
        };

        ConsoleStyler.WriteBotLine($"\nRisk Level: {level}");
        ConsoleStyler.DrawDivider();
        ConsoleStyler.WriteBotLine("Recommendations:");
        
        foreach (var recommendation in recommendations)
        {
            ConsoleStyler.WriteBotLine($"• {recommendation}");
        }

        ConsoleStyler.DrawDivider();
    }
}
