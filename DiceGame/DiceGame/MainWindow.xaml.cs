using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace DiceGame
{
    public partial class MainWindow : Window
    {
        private const string ApiUrl = "https://random.org";
        private static readonly HttpClient _http = new HttpClient();
        private readonly Random _rnd = new Random();

        private int _score1, _score2, _round = 1;
        private bool _isFirstPlayer = true;

        public MainWindow()
        {
            InitializeComponent();
            DrawDice(Dice1Canvas, 1);
            DrawDice(Dice2Canvas, 6);
        }

        private bool IsVsComputer => ModeComboBox.SelectedIndex == 1;

        private void ModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Player2Title == null) return;
            Player2Title.Text = IsVsComputer ? "Компьютер" : "Игрок 2";
            ResetButton_Click(null, null);
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _score1 = _score2 = 0;
            _round = 1;
            _isFirstPlayer = true;
            Player1ScoreText.Text = Player2ScoreText.Text = "0";
            RollButton.IsEnabled = true;
            StatusText.Text = "Раунд 1/5. Ход: Игрок 1";
        }

        private async void RollButton_Click(object sender, RoutedEventArgs e)
        {
            await PlayTurnAsync();

            if (IsVsComputer && !_isFirstPlayer && _round <= 5)
            {
                await Task.Delay(600);
                await PlayTurnAsync();
            }
        }

        private async Task PlayTurnAsync()
        {
            RollButton.IsEnabled = false;
            string current = _isFirstPlayer ? "Игрок 1" : (IsVsComputer ? "Компьютер" : "Игрок 2");
            StatusText.Text = $"{current} бросает кости...";

            int[] dice = await GetDiceAsync();

            for (int i = 0; i < 10; i++)
            {
                DrawDice(Dice1Canvas, _rnd.Next(1, 7));
                DrawDice(Dice2Canvas, _rnd.Next(1, 7));
                Dice1Rotate.Angle = (i % 2 == 0) ? 10 : -10;
                Dice2Rotate.Angle = -Dice1Rotate.Angle;
                await Task.Delay(50);
            }

            Dice1Rotate.Angle = Dice2Rotate.Angle = 0;
            DrawDice(Dice1Canvas, dice[0]);
            DrawDice(Dice2Canvas, dice[1]);

            int sum = dice[0] + dice[1];
            if (_isFirstPlayer)
            {
                _score1 += sum;
                Player1ScoreText.Text = _score1.ToString();
            }
            else
            {
                _score2 += sum;
                Player2ScoreText.Text = _score2.ToString();
                _round++;
            }

            if (_round > 5)
            {
                string second = IsVsComputer ? "Компьютер" : "Игрок 2";
                StatusText.Text = _score1 > _score2 ? "Победил Игрок 1!" : _score2 > _score1 ? $"Победил {second}!" : "Ничья!";
                return;
            }

            _isFirstPlayer = !_isFirstPlayer;
            string next = _isFirstPlayer ? "Игрок 1" : (IsVsComputer ? "Компьютер" : "Игрок 2");
            StatusText.Text = $"Выпало {dice[0]} и {dice[1]} (+{sum}). Раунд {_round}/5. Ход: {next}";
            RollButton.IsEnabled = !IsVsComputer || _isFirstPlayer;
        }

        private async Task<int[]> GetDiceAsync()
        {
            try
            {
                string text = await _http.GetStringAsync(ApiUrl);
                string[] parts = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                return new[] { int.Parse(parts[0]), int.Parse(parts[1]) };
            }
            catch
            {
                return new[] { _rnd.Next(1, 7), _rnd.Next(1, 7) };
            }
        }

        private void DrawDice(Canvas canvas, int value)
        {
            canvas.Children.Clear();
            double[] pos = { 25, 60, 95 };

            void Dot(int col, int row)
            {
                var el = new Ellipse { Width = 18, Height = 18, Fill = Brushes.Black };
                Canvas.SetLeft(el, pos[col] - 9);
                Canvas.SetTop(el, pos[row] - 9);
                canvas.Children.Add(el);
            }

            if (value == 1 || value == 3 || value == 5) Dot(1, 1);
            if (value >= 2) { Dot(0, 0); Dot(2, 2); }
            if (value >= 4) { Dot(2, 0); Dot(0, 2); }
            if (value == 6) { Dot(0, 1); Dot(2, 1); }
        }
    }
}
