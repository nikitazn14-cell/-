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

namespace Спортивный_клуб
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly ObservableCollection<User> users = new();
        
        public LoginWindow()
        {
            InitializeComponent();
            MainDataGrid.ItemsSource = users;
        }

        private void Добавить(object sender, RoutedEventArgs e)
        {
            var win = new Dobavit();
            if (win.ShowDialog() == true && win.CreatedUser != null)
            {
                win.CreatedUser.ID = users.Count + 1; 
                users.Add(win.CreatedUser);
            }
        }

        private void Редактировать(object sender, RoutedEventArgs e)
        {
            var FFF = new Redacthiy();
            if (MainDataGrid.SelectedItem is User selectedUser)
            {
                if (FFF.ShowDialog() == true && FFF.CreatedUser != null)
                {
                    FFF.CreatedUser.ID = users.Count;
                    users.Add(FFF.CreatedUser);
                    users.Remove(selectedUser);
                }
            }
        }

        private void Удалить(object sender, RoutedEventArgs e)
        {
            if (MainDataGrid.SelectedItem is User selectedUser)
            {
                var result = MessageBox.Show($"Удалить запись о {selectedUser.FIO}?", "Подтверждения удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result != MessageBoxResult.Yes)
                {
                    e.Handled = true;
                }
                else
                {
                    users.Remove(selectedUser);
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите строку в таблице.");
                return;
            }
        }

        private void Обновить(object sender, RoutedEventArgs e)
        {

        }
    }
}
