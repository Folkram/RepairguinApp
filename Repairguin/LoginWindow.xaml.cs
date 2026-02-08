using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Repairguin
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private string Login {  get; set; }
        private string Password { get; set; }

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            Login = LoginTextBox.Text;
            Password = PasswordBox.Password;

            try
            {
                // search for a record by login
                Users loginUser = RepairguinEntities.GetContext().Users.Where(u => u.Login == Login).FirstOrDefault();

                // password verification (if no record is found => null)
                if (loginUser != null && BCrypt.Net.BCrypt.Verify(Password, loginUser.PasswordHash))
                {
                    // display a dialog window
                    this.Opacity = 0.5;
                    ConfirmCloseWindow confirm = new ConfirmCloseWindow("Успех", $"Добро пожаловать, {loginUser.Login}", true, true)
                    {
                        Owner = this
                    };

                    if (confirm.ShowDialog() == false)
                    {
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close();
                    }
                }
                else
                {
                    this.Opacity = 0.5;
                    ConfirmCloseWindow confirm = new ConfirmCloseWindow("Ошибка", "Ошибка в логине или пароле", true, false)
                    {
                        Owner = this
                    };

                    if (confirm.ShowDialog() == false)
                        this.Opacity = 1.0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }
    }
}
