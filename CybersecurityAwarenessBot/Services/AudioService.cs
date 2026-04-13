using System.Speech.Synthesis;

namespace CybersecurityAwarenessBot.Services;

public class AudioService
{
    public void PlayGreeting()
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            using var synthesizer = new SpeechSynthesizer();
            
            // Configure voice settings
            synthesizer.Rate = 0;  // Normal speaking rate
            synthesizer.Volume = 100;
            
            // Speak the greeting
            string greeting = "Welcome to the Cybersecurity Awareness Assistant. I'm here to help you stay safe online.";
            synthesizer.Speak(greeting);
        }
        catch
        {
            // Silently continue if speech synthesis fails
        }
    }

    public void SpeakResponse(string text)
    {
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        try
        {
            using var synthesizer = new SpeechSynthesizer();
            synthesizer.Rate = 0;
            synthesizer.Volume = 100;
            synthesizer.Speak(text);
        }
        catch
        {
            // Silently continue if speech synthesis fails
        }
    }
}