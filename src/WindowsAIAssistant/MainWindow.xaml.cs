using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace WindowsAIAssistant;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _pulseTimer;
    private bool _listening;

    public MainWindow()
    {
        InitializeComponent();
        _pulseTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(950) };
        _pulseTimer.Tick += (_, _) => PulseOrb();
        _pulseTimer.Start();
    }

    private void PulseOrb()
    {
        var scale = new ScaleTransform(1, 1);
        Orb.RenderTransformOrigin = new Point(0.5, 0.5);
        Orb.RenderTransform = scale;
        var factor = _listening ? 1.10 : 1.035;
        var duration = TimeSpan.FromMilliseconds(_listening ? 380 : 850);
        scale.BeginAnimation(ScaleTransform.ScaleXProperty, new DoubleAnimation(1, factor, duration) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever });
        scale.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, factor, duration) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever });
    }

    private void TalkButton_Click(object sender, RoutedEventArgs e)
    {
        _listening = !_listening;
        StateText.Text = _listening ? "Режим прослушивания (демо)" : "Я на связи";
        TalkButton.Content = _listening ? "Остановить" : "Начать разговор";
        _pulseTimer.Stop();
        PulseOrb();
        _pulseTimer.Start();
    }

    private void SendButton_Click(object sender, RoutedEventArgs e) => SendPrompt();

    private void PromptBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            SendPrompt();
            e.Handled = true;
        }
    }

    private void SendPrompt()
    {
        var prompt = PromptBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(prompt) || prompt == "Напиши, что нужно сделать...") return;
        StateText.Text = "Поле ввода работает — подключение AI будет следующим этапом";
        PromptBox.Text = string.Empty;
    }

    private void PromptBox_GotFocus(object sender, RoutedEventArgs e)
    {
        if (PromptBox.Text == "Напиши, что нужно сделать...")
            PromptBox.Text = string.Empty;
    }

    private void PromptBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PromptBox.Text))
            PromptBox.Text = "Напиши, что нужно сделать...";
    }

    protected override void OnClosed(EventArgs e)
    {
        _pulseTimer.Stop();
        base.OnClosed(e);
    }
}
