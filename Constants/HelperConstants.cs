

namespace Task4.Constants;

public static class HelperConstants
{
    public const int QuestionMaxLength = 500;
    public const int HistoryMaxMessages = 6;
    public const int HistoryMessageMaxLength = 1000;
    public const int RecentRoundHistoryMaxCount = 12;
    public const int MaximumToolIterations = 5;
    public const string DefaultModel = "openai/gpt-oss-120b";
    public const string DoesMoveBeatToolName = "does_move_beat";
    public const string MovesBeatenByToolName = "moves_beaten_by";
    public const string MovesThatBeatToolName = "moves_that_beat";
    public const string FirstMoveTitleArgumentName = "first_move_title";
    public const string SecondMoveTitleArgumentName = "second_move_title";
    public const string MoveTitleArgumentName = "move_title";

}
