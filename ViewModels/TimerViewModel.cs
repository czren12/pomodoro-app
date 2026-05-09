using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using pomodoro_app.Helpers;

namespace pomodoro_app.ViewModels;

public class TimerViewModel : INotifyPropertyChanged
{
    private readonly DispatcherTimer _timer;
    private TimerMode _currentMode;
    private int _timeLeft;
    private int _totalSeconds;
    private bool _isRunning;

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action? TimerCompleted;

    public TimerViewModel()
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;

        ToggleTimerCommand = new RelayCommand(ToggleTimer);
        ResetCommand = new RelayCommand(Reset);
        SetFocusCommand = new RelayCommand(() => SwitchMode(TimerMode.Focus));
        SetShortBreakCommand = new RelayCommand(() => SwitchMode(TimerMode.ShortBreak));
        SetLongBreakCommand = new RelayCommand(() => SwitchMode(TimerMode.LongBreak));

        _currentMode = TimerMode.Focus;
        _timeLeft = _totalSeconds = _currentMode.GetDurationSeconds();
    }

    public string TimeDisplay => $"'{_timeLeft / 60:D2}:{_timeLeft % 60:D2}'";

    public string ModeLabel => _currentMode.GetLabel();

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            _isRunning = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(StartButtonText));
        }
    }

    public string StartButtonText => IsRunning ? "暂停" : "开始";

    public double Progress => _totalSeconds > 0 ? (double)(_totalSeconds - _timeLeft) / _totalSeconds : 0;

    public ICommand ToggleTimerCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand SetFocusCommand { get; }
    public ICommand SetShortBreakCommand { get; }
    public ICommand SetLongBreakCommand { get; }

    public TimerMode CurrentMode
    {
        get => _currentMode;
        set
        {
            _currentMode = value;
            OnPropertyChanged();
        }
    }

    private void ToggleTimer()
    {
        if (IsRunning)
            Stop();
        else
            Start();
    }

    public void Start()
    {
        if (_timeLeft <= 0) return;
        IsRunning = true;
        _timer.Start();
    }

    public void Stop()
    {
        IsRunning = false;
        _timer.Stop();
    }

    public void Reset()
    {
        Stop();
        _timeLeft = _totalSeconds = _currentMode.GetDurationSeconds();
        RefreshAll();
    }

    private void SwitchMode(TimerMode mode)
    {
        CurrentMode = mode;
        Stop();
        _timeLeft = _totalSeconds = mode.GetDurationSeconds();
        RefreshAll();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_timeLeft > 0)
        {
            _timeLeft--;
            OnPropertyChanged(nameof(TimeDisplay));
            OnPropertyChanged(nameof(Progress));
        }
        else
        {
            Stop();
            TimerCompleted?.Invoke();
        }
    }

    private void RefreshAll()
    {
        OnPropertyChanged(nameof(TimeDisplay));
        OnPropertyChanged(nameof(ModeLabel));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(StartButtonText));
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class RelayCommand : ICommand
{
    private readonly Action _execute;
    public RelayCommand(Action execute) => _execute = execute;
    public event EventHandler? CanExecuteChanged;
    public bool CanExecute(object? parameter) => true;
    public void Execute(object? parameter) => _execute();
}
