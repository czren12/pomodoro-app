using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using pomodoro_app.Helpers;
using pomodoro_app.ViewModels;

namespace pomodoro_app;

public partial class MainWindow : Window
{
    private readonly TimerViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();
        _vm = new TimerViewModel();
        DataContext = _vm;

        _vm.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(TimerViewModel.Progress))
                UpdateProgress();
        };

        _vm.TimerCompleted += OnTimerCompleted;
        UpdateProgress();
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private void UpdateProgress()
    {
        double progress = _vm.Progress;
        double circumference = 160 * Math.PI;
        double dashLength = circumference * progress;
        double dashGap = circumference - dashLength;
        ProgressCircle.StrokeDashArray = new DoubleCollection { dashLength, dashGap > 0 ? dashGap : 0.001 };
    }

    private void OnTimerCompleted()
    {
        // Flash window to notify user
        var flash = new DoubleAnimation(0.5, 1, TimeSpan.FromMilliseconds(200));
        flash.AutoReverse = true;
        flash.RepeatBehavior = new RepeatBehavior(3);
        BeginAnimation(OpacityProperty, flash);
    }
}
