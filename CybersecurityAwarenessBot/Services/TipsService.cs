namespace CybersecurityAwarenessBot.Services;

public class TipsService
{
    private readonly AudioService _audioService;
    private readonly string[] _tips = new[]
    {
        "Always enable multi-factor authentication (MFA) on important accounts like email and banking.",
        "Update your software and operating system regularly. Updates often contain critical security patches.",
        "Use a password manager to create and store unique passwords for each account.",
        "Never share your OTP (One-Time Password) with anyone, not even bank or platform support staff.",
        "Check your email account recovery options. Update backup email and phone numbers.",
        "Use a VPN when connecting to public Wi-Fi networks to encrypt your traffic.",
        "Verify website HTTPS connection before entering sensitive information.",
        "Back up important files regularly to protect against ransomware attacks.",
        "Hover over links in emails to see the real destination before clicking.",
        "Use strong passwords: mix uppercase, lowercase, numbers, and symbols.",
        "Review your social media privacy settings and limit personal information visibility.",
        "Enable login alerts on your accounts to detect unauthorized access attempts.",
        "Don't download files from untrusted sources or unknown email senders.",
        "Clear your browser cache and cookies regularly.",
        "Use different passwords for different accounts - never reuse passwords.",
        "Be cautious of phishing emails that create a sense of urgency.",
        "Verify caller identity before sharing any information over the phone.",
        "Enable automatic security updates on all devices.",
        "Use a strong lock screen password on your mobile devices.",
        "Report suspicious emails to your IT team instead of clicking them."
    };

    public TipsService(AudioService audioService)
    {
        _audioService = audioService;
    }

    public void DisplayTipOfTheDay()
    {
        var random = new Random();
        var tip = _tips[random.Next(_tips.Length)];

        ConsoleStyler.WriteBotLine("💡 Tip of the Day:");
        ConsoleStyler.WriteBotLine(tip);
        ConsoleStyler.DrawDivider();
        _audioService.SpeakResponse($"Tip of the day: {tip}");
    }

    public void DisplayRandomTip()
    {
        var random = new Random();
        var tip = _tips[random.Next(_tips.Length)];
        ConsoleStyler.WriteBotLine(tip);
        _audioService.SpeakResponse(tip);
    }
}
