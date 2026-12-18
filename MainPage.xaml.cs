using System;
using System.Timers;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Maui_clock
{
    // логика времени
    public class ClockModel
    {
        public int GetHour() { return DateTime.Now.Hour; }
        public int GetMinute() { return DateTime.Now.Minute; }
        public int GetSecond() { return DateTime.Now.Second; }
    }

    // стрелки
    public class ClockRenderer
    {
        private ClockModel _model;

        public ClockRenderer(ClockModel model)
        {
            _model = model;
        }

        public void Draw(BoxView hourHand, BoxView minuteHand, BoxView secondHand)
        {
            double hourAngle = (_model.GetHour() % 12) * 30 + (_model.GetMinute() * 0.5);
            double minuteAngle = _model.GetMinute() * 6 + (_model.GetSecond() * 0.1);
            double secondAngle = _model.GetSecond() * 6;

            hourHand.Rotation = hourAngle;
            minuteHand.Rotation = minuteAngle;
            secondHand.Rotation = secondAngle;
        }
    }

    
    public partial class MainPage : ContentPage
    {
        private ClockModel _model;
        private ClockRenderer _renderer;
        private System.Timers.Timer _timer;
        private BoxView _hourHand;
        private BoxView _minuteHand;
        private BoxView _secondHand;

        public MainPage()
        {
            InitializeComponent();
            BackgroundColor = Color.FromArgb("#F0F0F0");

            // Контейнер 300x300 по центру экрана
            var clockGrid = new Grid
            {
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                WidthRequest = 300,
                HeightRequest = 300
            };

            // Циферблат
            clockGrid.Children.Add(new Ellipse
            {
                Stroke = Brush.Black,
                StrokeThickness = 4,
                Fill = Brush.White,
                HorizontalOptions = LayoutOptions.Fill,
                VerticalOptions = LayoutOptions.Fill
            });

            // Секундная стрелка (длинная, красная)
            _secondHand = CreateHand(Colors.Red, 2, 130);
            clockGrid.Children.Add(_secondHand);

            // Минутная стрелка
            _minuteHand = CreateHand(Colors.Black, 5, 110);
            clockGrid.Children.Add(_minuteHand);

            // Часовая стрелка
            _hourHand = CreateHand(Colors.Black, 8, 80);
            clockGrid.Children.Add(_hourHand);

            // Центральная точка (рисуется поверх стрелок)
            clockGrid.Children.Add(new Ellipse
            {
                WidthRequest = 14,
                HeightRequest = 14,
                Fill = Brush.Black,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            });

            Content = clockGrid;

            // Логика
            _model = new ClockModel();
            _renderer = new ClockRenderer(_model);

            _timer = new System.Timers.Timer(100);
            _timer.Elapsed += OnTimer;
            _timer.AutoReset = true;
            _timer.Start();
        }

        // Вспомогательный метод — создает стрелку и центрирует её
        private BoxView CreateHand(Color color, double width, double height)
        {
            return new BoxView
            {
                Color = color,
                WidthRequest = width,
                HeightRequest = height,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                AnchorY = 1, // Точка вращения — внизу стрелки
                Rotation = 0,
                // Сдвигаем стрелку вверх на половину её длины,
                // чтобы нижний конец оказался точно в центре контейнера
                TranslationY = -height / 2
            };
        }

        private void OnTimer(object? sender, ElapsedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                _renderer.Draw(_hourHand, _minuteHand, _secondHand);
            });
        }
    }
}