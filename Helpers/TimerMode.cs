namespace pomodoro_app.Helpers;

public enum TimerMode
{
    Focus,
    ShortBreak,
    LongBreak
}

public static class TimerModeExtensions
{
    public static int GetDurationSeconds(this TimerMode mode) => mode switch
    {
        TimerMode.Focus => 25 * 60,
        TimerMode.ShortBreak => 5 * 60,
        TimerMode.LongBreak => 15 * 60,
        _ => 25 * 60
    };

    public static string GetLabel(this TimerMode mode) => mode switch
    {
        TimerMode.Focus => "专注时间",
        TimerMode.ShortBreak => "短休息",
        TimerMode.LongBreak => "长休息",
        _ => "专注时间"
    };
}
