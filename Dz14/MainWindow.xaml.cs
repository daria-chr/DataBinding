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

namespace Dz14
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string user = Uesername.Text;
            string pass = Password.Password;
            if (user == "student" && pass == "pass123")
            {
                MessageBox.Show($"Добро пожаловать {user}");
                Uesername.Text = "";
                Password.Password = "";
            }
            else
            {
                MessageBox.Show("Неверные данные");
            }
        }
    }
}