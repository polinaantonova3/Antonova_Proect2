using System.Windows;
using System.Windows.Controls;

namespace Antonova_Proect2
{
    public partial class MainWindow : Window
    {
        private int totalWater = 0;
        private List<string> history = new List<string>();
        private int dailyGoal = 2000;
        public MainWindow()
        {
            InitializeComponent();
            UpdateDisplay();
        }
        private void AddWater_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            int amount = 0;
            switch (button.Content.ToString())
            {
                case "100 мл": amount = 100; break;
                case "250 мл": amount = 250; break;
                case "500 мл": amount = 500; break;
            }
            totalWater += amount;
            string time = DateTime.Now.ToString("HH:mm");
            history.Add($"{time} +{amount} мл");
            UpdateDisplay();
            if (totalWater >= dailyGoal)
            {
                MessageBox.Show("Поздравляем! Вы достигли дневной цели!",
                    "Цель достигнута",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        private void UpdateDisplay()
        {
            WaterProgress.Value = totalWater;
            ProgressText.Text = $"Выпито: {totalWater} / {dailyGoal} мл";
            TotalAmountText.Text = $"{totalWater} мл";
            int glasses = (int)Math.Ceiling(totalWater / 250.0);
            GlassesText.Text = glasses.ToString();
            HistoryListBox.Items.Clear();
            int startIndex = Math.Max(0, history.Count - 5);
            for (int i = startIndex; i < history.Count; i++)
            {
                HistoryListBox.Items.Add(history[i]);
            }
            if (HistoryListBox.Items.Count > 0)
            {
                HistoryListBox.ScrollIntoView(HistoryListBox.Items[HistoryListBox.Items.Count - 1]);
            }
        }
        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Сбросить все данные за сегодня?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                totalWater = 0;
                history.Clear();
                UpdateDisplay();
            }
        }
        private void GoalButton_Click(object sender, RoutedEventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите новую дневную цель (в мл):",
                "Изменение цели",
                dailyGoal.ToString(),
                (int)(Left + Width / 2),
                (int)(Top + Height / 2));

            if (int.TryParse(input, out int newGoal) && newGoal > 0)
            {
                dailyGoal = newGoal;
                GoalButton.Content = $"Цель: {dailyGoal} мл";
                UpdateDisplay();
            }
        }
    }
}