using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Спортивный_клуб
{
    /// <summary>
    /// Логика взаимодействия для Redacthiy.xaml
    /// </summary>
    public partial class Redacthiy : Window
    {
        public User CreatedUser { get; set; }
        public Redacthiy()
        {
            InitializeComponent();

        }

        private void Отмена_редактирования(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Сохранить_редактирование(object sender, RoutedEventArgs e)
        {
            if (!ПроверкаФИО()) // проверка корректности ФИО
            {
                MessageBox.Show(
                    "Что-то не так введено это может быть Имя Фамилия Отчество.\n",
                    "Ошибка ФИО",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                фиобокс_редактирование.Focus(); //  фокус ввода — то есть элемент станет активным: сюда будут приходить нажатия клавиш, и пользователь сможет сразу начать с ним работать. 
                фиобокс_редактирование.Clear(); // очистка при некорректном вводе
                return;
            }
            else if (!Проверка(телефончик_редактироваие.Text, out string normalizedPhone)) // проверка номера телефона
            {
                MessageBox.Show(
                    "Телефон должен содержать ровно 11 цифр и начинаться с 7 или 8.\n" +
                    "Примеры: 79001234567, 89001234567.",
                    "Ошибка телефона",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                телефончик_редактироваие.Focus();
                телефончик_редактироваие.Clear();
                return;
            }
            else if (!датарождения_редактирование.SelectedDate.HasValue || !ПроверкаДатыРождения()) // проверка даты рождения
            {
                MessageBox.Show("Пожалуйста, введите корректную дату рождения");
                датарождения_редактирование.Focus();
                датарождения_редактирование.SelectedDate = null; // стераеться при невером вводе
                return;
            }
            else if (!датаначалаабонем_редактирование.SelectedDate.HasValue) // проверка даты начала абонемента
            {
                MessageBox.Show("Пожалуйста, выберите дату начала абонемента.");
                датаначалаабонем_редактирование.Focus();
                return;
            }
            else //если все введено правильно то создаеться пользователь и поля заполняються
            {
                CreatedUser = new User
                {
                    ID = 0, // номер по списку
                    FIO = фиобокс_редактирование.Text,
                    BirthDate = датарождения_редактирование.SelectedDate.Value,
                    Phone = normalizedPhone,
                    SubscriptionStart = датаначалаабонем_редактирование.SelectedDate.Value,
                    SubscriptionEnd = датаначалаабонем_редактирование.SelectedDate.Value.AddDays(365) // дата окончание вычитаеться из даты начала и 365 дней
                };

                this.DialogResult = true;
                this.Close(); // закрытие окна
            }
        }

        private void телефончик_превиев(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true;
                    break;
                }
            }
        }

        private void ФИО_превиев(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                // Разрешаем: буквы (любые, в т.ч. кириллица), пробел, дефис
                if (!char.IsLetter(c) && c != ' ' && c != '-')
                {
                    e.Handled = true; // блокируем ввод этого символа
                    break;
                }
            }
        }
        private bool ПроверкаДатыРождения() // проверка на возраст
        {
            var birthDate = датарождения_редактирование.SelectedDate.Value;
            int age = DateTime.Now.Year - birthDate.Year;
            if (age < 7 || age > 100)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        private bool Проверка(string rawText, out string normalized)
        {
            normalized = null; // Обязательно инициализируем out-параметр
            string digits = new string(rawText.Where(char.IsDigit).ToArray());
            if (digits.Length != 11)
                return false;
            char first = digits[0];
            if (first != '7' && first != '8')
                return false;
            normalized = "+7" + digits.Substring(1); // в DataGrit вставляет всегда номер с +7
            return true;
        }
        private bool ПроверкаФИО() // проверка фио на длину символов
        {
            if (фиобокс_редактирование.Text.Length >= 7 && фиобокс_редактирование.Text.Length <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
