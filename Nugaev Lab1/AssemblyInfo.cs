using System;
using System.Windows;
using System.Windows.Input;

namespace LabRab1
{
    public partial class MainWindow : Window
    {
        private MyDate? current = null;   // текущая дата

        public MainWindow()
        {
            InitializeComponent();
        }

        // Валидация: в поля ввода разрешены только цифры
        private void DateBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            int val;
            if (!int.TryParse(e.Text, out val))
            {
                e.Handled = true; // отклоняем ввод не-цифры
            }
        }

        // Считать дату из полей с проверкой
        private MyDate ReadDate()
        {
            // Все три поля должны быть заполнены
            if (string.IsNullOrWhiteSpace(DayBox.Text) ||
                string.IsNullOrWhiteSpace(MonthBox.Text) ||
                string.IsNullOrWhiteSpace(YearBox.Text))
            {
                MessageBox.Show("Заполните все три поля: день, месяц, год.");
                return null;
            }

            // В полях должны быть числа
            int d, m, y;
            if (!int.TryParse(DayBox.Text, out d) ||
                !int.TryParse(MonthBox.Text, out m) ||
                !int.TryParse(YearBox.Text, out y))
            {
                MessageBox.Show("В полях должны быть только числа.");
                return null;
            }

            // Дата должна существовать (31 февраля не пройдёт)
            if (!MyDate.Exists(d, m, y))
            {
                MessageBox.Show("Такой даты не существует. Проверьте день, месяц и год.");
                return null;
            }

            try
            {
                return new MyDate(d, m, y);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
        }

        // Записать дату обратно в текстовые поля
        private void WriteDate(MyDate date)
        {
            DayBox.Text = date.Day.ToString("00");
            MonthBox.Text = date.Month.ToString("00");
            YearBox.Text = date.Year.ToString("0000");
        }

        // Кнопка «Увеличить год на 1» (метод 1)
        private void BtnIncYear_Click(object sender, RoutedEventArgs e)
        {
            current = ReadDate();
            if (current == null) return;

            try
            {
                current.IncreaseYear();
                WriteDate(current); // результат сразу в текстбоксах
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Кнопка «Уменьшить дату на 2 дня» (метод 2)
        private void BtnDecTwoDays_Click(object sender, RoutedEventArgs e)
        {
            current = ReadDate();
            if (current == null) return;

            current.DecreaseTwoDays();
            WriteDate(current); // результат сразу в текстбоксах
        }
    }
}
