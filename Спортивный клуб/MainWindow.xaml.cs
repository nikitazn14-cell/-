using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Спортивный_клуб
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool Разрешение = false; 
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Vhod(object sender, RoutedEventArgs e)
        {
            if (LoginBox.Text == "admin" && PasswodBox.Password == "12345")
            {
                LoginWindow login = new LoginWindow();
                Разрешение = true;   // разрешаем закрытие без подтверждения
                Close();              // вызываем закрытие программно
                login.ShowDialog();
            }
            else
            {
                MessageBox.Show("Ошибка авторизации. Проверьте логин и пароль");
                LoginBox.Text = "";
                PasswodBox.Password = "";
            }
        }

        private void Button_Vihod(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (Разрешение == false)
            {
                var result = MessageBox.Show(
                    "Вы уверены, что хотите закрыть окно?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                {
                    e.Cancel = true;  // отменяем закрытие
                }
            }
        }
    }
}