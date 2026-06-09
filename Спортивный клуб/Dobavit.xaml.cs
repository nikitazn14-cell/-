using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace Спортивный_клуб
{
    /// <summary>
    /// Логика взаимодействия для Dobavit.xaml
    /// </summary>
    public partial class Dobavit : Window
    {
        public User CreatedUser { get; set; } // user который будет добвалять в DataGrit
        public Dobavit()
        {
            InitializeComponent();
        }

        private void Отмена(object sender, RoutedEventArgs e) // кнопка отмены
        {
            this.Close();
        }

        private void Сохранить(object sender, RoutedEventArgs e) // кнопка сохранить пользователя
        {
            if (!ПроверкаФИО()) // проверка корректности ФИО
            {
                MessageBox.Show(
                    "Что-то не так введено это может быть Имя Фамилия Отчество.\n",
                    "Ошибка ФИО",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                фиобокс.Focus(); //  фокус ввода — то есть элемент станет активным: сюда будут приходить нажатия клавиш, и пользователь сможет сразу начать с ним работать. 
                фиобокс.Clear(); // очистка при некорректном вводе
                return;
            }
            else if (!Проверка(телефончик.Text, out string normalizedPhone)) // проверка номера телефона
            {
                MessageBox.Show(
                    "Телефон должен содержать ровно 11 цифр и начинаться с 7 или 8.\n" +
                    "Примеры: 79001234567, 89001234567.",
                    "Ошибка телефона",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                телефончик.Focus();
                телефончик.Clear();
                return;
            }
            else if (!датарождения.SelectedDate.HasValue || !ПроверкаДатыРождения()) // проверка даты рождения
            {
                MessageBox.Show("Пожалуйста, введите корректную дату рождения");
                датарождения.Focus();
                датарождения.SelectedDate = null; // стераеться при невером вводе
                return;
            }
            else if (!датаначалаабонем.SelectedDate.HasValue) // проверка даты начала абонемента
            {
                MessageBox.Show("Пожалуйста, выберите дату начала абонемента.");
                датаначалаабонем.Focus();
                return;
            }
            else //если все введено правильно то создаеться пользователь и поля заполняються
            {
                CreatedUser = new User
                {
                    ID = 0, // номер по списку
                    FIO = фиобокс.Text,
                    BirthDate = датарождения.SelectedDate.Value,
                    Phone = normalizedPhone,
                    SubscriptionStart = датаначалаабонем.SelectedDate.Value,
                    SubscriptionEnd = датаначалаабонем.SelectedDate.Value.AddDays(365) // дата окончание вычитаеться из даты начала и 365 дней
                };

                this.DialogResult = true;
                this.Close(); // закрытие окна
            }
        }


        private void телефончик_превиев(object sender, TextCompositionEventArgs e) // не дает вводить текст в поле телефона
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
            if (фиобокс.Text.Length >= 7 && фиобокс.Text.Length <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void ФИО_превиев(object sender, TextCompositionEventArgs e) //не дает печатать цифры только символы и пробелы с деффисами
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
            var birthDate = датарождения.SelectedDate.Value;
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
    }
}
