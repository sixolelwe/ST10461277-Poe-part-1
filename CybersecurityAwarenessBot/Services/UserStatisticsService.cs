namespace CybersecurityAwarenessBot.Services;

public class UserStatisticsService
{
    private int _questionsAsked = 0;
    private int _quizzesCompleted = 0;
    private int _assessmentsCompleted = 0;
    private DateTime _sessionStartTime;
    private readonly List<string> _interactionHistory = new();

    public UserStatisticsService()
    {
        _sessionStartTime = DateTime.Now;
    }

    public void RecordQuestion()
    {
        _questionsAsked++;
        _interactionHistory.Add($"[{DateTime.Now:HH:mm:ss}] Question asked");
    }

    public void RecordQuizCompletion()
    {
        _quizzesCompleted++;
        _interactionHistory.Add($"[{DateTime.Now:HH:mm:ss}] Quiz completed");
    }

    public void RecordAssessmentCompletion()
    {
        _assessmentsCompleted++;
        _interactionHistory.Add($"[{DateTime.Now:HH:mm:ss}] Risk assessment completed");
    }

    public void DisplayStatistics()
    {
        var sessionDuration = DateTime.Now - _sessionStartTime;
        ConsoleStyler.DrawDivider();
        ConsoleStyler.WriteBotLine("📊 Your Learning Statistics:");
        ConsoleStyler.WriteBotLine($"Questions Asked: {_questionsAsked}");
        ConsoleStyler.WriteBotLine($"Quizzes Completed: {_quizzesCompleted}");
        ConsoleStyler.WriteBotLine($"Risk Assessments: {_assessmentsCompleted}");
        ConsoleStyler.WriteBotLine($"Session Duration: {sessionDuration.Minutes} minutes {sessionDuration.Seconds} seconds");
        
        var totalInteractions = _questionsAsked + _quizzesCompleted + _assessmentsCompleted;
        if (totalInteractions > 0)
        {
            ConsoleStyler.WriteBotLine($"Total Interactions: {totalInteractions}");
        }

        ConsoleStyler.DrawDivider();
    }
}
