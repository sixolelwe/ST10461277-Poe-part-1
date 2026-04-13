namespace CybersecurityAwarenessBot.Services;

public class ResponseService
{
    public string GetResponse(string input, string userName)
    {
        var normalized = input.Trim().ToLowerInvariant();

        // Help and General Commands
        if (ContainsAny(normalized, "help", "what can i ask", "topics", "commands"))
        {
            return "You can ask about: passwords, phishing, links/URLs, social engineering, MFA/2FA, malware, data protection, mobile security, email security, and cybersecurity tips. Try 'quiz' for a knowledge test or 'assess' for a risk assessment.";
        }

        if (normalized is "how are you" or "how are you?" or "how r you")
        {
            return $"I'm alert and ready to help, {userName}. Your online safety is my priority.";
        }

        if (ContainsAny(normalized, "what's your purpose", "what is your purpose", "purpose", "who are you"))
        {
            return "I'm your Cybersecurity Awareness Assistant. My purpose is to help South African citizens identify cyber threats and practice safer online behavior. Type 'quiz' to test your knowledge or 'assess' for a risk assessment.";
        }

        // Password Security
        if (ContainsAny(normalized, "password", "passcode", "pin", "credential"))
        {
            return "Password Best Practices: Use 12+ characters with uppercase, lowercase, numbers, and symbols. Never reuse passwords across accounts. Use a password manager. Enable multi-factor authentication (MFA) for important accounts. Never share your password, even with support staff.";
        }

        // Phishing and Email Security
        if (ContainsAny(normalized, "phishing", "scam", "fake email", "otp", "one time pin", "urgent email"))
        {
            return "Phishing Red Flags: Urgent requests for personal info, spelling errors, suspicious sender address, requests to 'verify' details, and unknown links. NEVER share OTPs or passwords. Check sender email carefully. Call organizations directly using official numbers to verify requests.";
        }

        // Links and URLs
        if (ContainsAny(normalized, "link", "url", "website", "browsing", "browser", "https"))
        {
            return "Safe Browsing Tips: Hover over links to preview the URL before clicking. Look for HTTPS (not HTTP) on sensitive sites. Avoid public Wi-Fi without a VPN. Bookmark official websites instead of using search results. Watch for misspelled domains (e.g., 'amaz0n' instead of 'amazon').";
        }

        // Social Engineering
        if (ContainsAny(normalized, "social engineering", "impersonation", "pretending", "verification", "trust"))
        {
            return "Social Engineering Defense: Attackers exploit trust with fabricated urgency. Always verify identities through official channels before sharing information. Don't pressure others into decisions. Be suspicious of callers asking for personal data or access. When in doubt, say 'I'll call you back' and use an official number.";
        }

        // Multi-Factor Authentication (MFA/2FA)
        if (ContainsAny(normalized, "mfa", "2fa", "two factor", "multi-factor", "authentication", "2-factor"))
        {
            return "Multi-Factor Authentication (MFA): MFA requires two forms of verification (something you know + something you have). Enable it on email, banking, and social media accounts. Common methods include SMS codes, authenticator apps, and security keys. This significantly improves account security.";
        }

        // Malware and Viruses
        if (ContainsAny(normalized, "malware", "virus", "ransomware", "infection", "suspicious file", "download"))
        {
            return "Protecting Against Malware: Keep antivirus software updated. Don't download files from untrusted sources. Don't open email attachments from unknown senders. Be cautious of file extensions that double up (like .pdf.exe). Use reputable software sources. Regular backups protect against ransomware.";
        }

        // Data Protection and Privacy
        if (ContainsAny(normalized, "data", "privacy", "personal information", "gdpr", "popia", "privacy settings", "social media"))
        {
            return "Data Protection: Review privacy settings on social media accounts. Limit personal information visibility. Be cautious about what you share online. Check who has access to your photos and posts. Use privacy-focused services. South Africa's POPIA requires companies to protect your data—report breaches to relevant authorities.";
        }

        // Mobile Security
        if (ContainsAny(normalized, "mobile", "phone", "android", "ios", "app", "smartphone", "tablet"))
        {
            return "Mobile Security: Use strong lock screen passwords. Keep your phone updated with latest security patches. Download apps only from official stores (Google Play, App Store). Review app permissions before installing. Enable remote wipe features. Use antivirus software on your device.";
        }

        // Updates and Patches
        if (ContainsAny(normalized, "update", "patch", "software", "windows", "security patch"))
        {
            return "Software Updates Matter: Updates contain critical security patches that fix vulnerabilities. Enable automatic updates on all devices. Don't delay important security updates. Update your operating system, browsers, and software regularly. Outdated software is a major security risk.";
        }

        // Backup and Recovery
        if (ContainsAny(normalized, "backup", "restore", "recovery", "ransomware", "disaster"))
        {
            return "Backup Strategy: Regularly back up important files to external drives or cloud storage. Use the 3-2-1 rule: 3 copies of data, 2 different media types, 1 offsite. Backups protect you from ransomware and hardware failures. Test your recovery process periodically.";
        }

        return $"I didn't quite understand that, {userName}. Could you rephrase? Try asking about passwords, phishing, links, MFA, malware, or type 'help' for all topics. You can also try 'quiz' or 'assess'.";
    }

    private static bool ContainsAny(string input, params string[] keywords)
    {
        return keywords.Any(input.Contains);
    }
}