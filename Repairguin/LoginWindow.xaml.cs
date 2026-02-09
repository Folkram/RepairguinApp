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
        private bool FirstTry {  get; set; }
        private Users LoginUser {  get; set; }
        private string Login {  get; set; }
        private string Password { get; set; }

        public LoginWindow()
        {
            InitializeComponent();
            FirstTry = true;
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {                

            Login = LoginTextBox.Text;
            Password = PasswordBox.Password;

            try
            {
                if (FirstTry)
                {
                    ConfirmCloseWindow loadingDB = new ConfirmCloseWindow("Подключение к базе данных...", "Первое подключение может занять несколько секунд", ConfirmCloseWindow.IconType.Progress, ConfirmCloseWindow.ButtonType.NoButton, false)
                    {
                        Owner = this
                    };
                    this.Opacity = 0.5;
                    loadingDB.Show();
                    // search for a record by login
                    LoginUser = RepairguinEntities.GetContext().Users.Where(u => u.Login == Login).FirstOrDefault();
                    loadingDB.Close();
                    this.Opacity = 1;
                    FirstTry = false;
                }

                // password verification (if no record is found => null)
                if (LoginUser != null && BCrypt.Net.BCrypt.Verify(Password, LoginUser.PasswordHash))
                {
                    // display a dialog window
                    this.Opacity = 0.5;
                    ConfirmCloseWindow confirm = new ConfirmCloseWindow("Успех", $"Добро пожаловать, {LoginUser.Login}", ConfirmCloseWindow.IconType.Information, ConfirmCloseWindow.ButtonType.Ok, true)
                    {
                        Owner = this
                    };

                    if (confirm.ShowDialog() == true)
                    {
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close();
                    }
                }
                else
                {
                    this.Opacity = 0.5;
                    ConfirmCloseWindow confirm = new ConfirmCloseWindow("Ошибка", "Ошибка в логине или пароле", ConfirmCloseWindow.IconType.Error, ConfirmCloseWindow.ButtonType.Ok, true)
                    {
                        Owner = this
                    };

                    if (confirm.ShowDialog() == true)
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
