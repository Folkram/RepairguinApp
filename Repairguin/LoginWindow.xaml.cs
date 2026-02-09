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
using static Repairguin.ConfirmCloseWindow;

namespace Repairguin
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private bool FirstTry {  get; set; } // first attempt to connect to database
        private Users LoginUser {  get; set; } // user entry from database
        private string Login {  get; set; } // input login
        private string Password { get; set; } // input password

        public LoginWindow()
        {
            InitializeComponent();
            FirstTry = true;
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {          
            // get input data
            Login = LoginTextBox.Text;
            Password = PasswordBox.Password;

            // try to connect to database
            try
            {
                if (FirstTry)
                {
                    // create message at first database connection
                    ConfirmCloseWindow loadingDB = new DIalogBuilder()
                        .SetTitle("Подключение к базе данных...")
                        .SetMessage("Первое подключение может занять несколько секунд")
                        .SetIcon(IconType.Progress)
                        .ShowDragPanel(false)
                        .WithButtons(ButtonType.NoButton)
                        .OwnerWindow(this)
                        .Build();

                    this.Opacity = 0.5; // blackout active window
                    loadingDB.Show();
                    // search for records by user login
                    // if login not found -> null
                    LoginUser = RepairguinEntities.GetContext().Users.Where(u => u.Login == Login).FirstOrDefault();

                    loadingDB.Close();
                    this.Opacity = 1; // back to normal

                    FirstTry = false;
                }
                else
                    LoginUser = RepairguinEntities.GetContext().Users.Where(u => u.Login == Login).FirstOrDefault();

                // password verification
                if (LoginUser != null && BCrypt.Net.BCrypt.Verify(Password, LoginUser.PasswordHash))
                {
                    // create successful message
                    ConfirmCloseWindow message = new DIalogBuilder() 
                        .SetTitle("Успех!")
                        .SetMessage($"Добро пожаловать, {LoginUser.Login}")
                        .OwnerWindow(this)
                        .Build();

                    this.Opacity = 0.5;
                    if (message.ShowDialog() == true)
                    {
                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();
                        this.Close();
                    }
                }
                // error at login
                else
                {
                    // create error message
                    ConfirmCloseWindow dialog = new DIalogBuilder()
                        .SetTitle("Ошибка!")
                        .SetMessage("Ошибка в логине или пароле")
                        .SetIcon(IconType.Error)
                        .OwnerWindow(this)
                        .Build();

                    this.Opacity = 0.5;
                    if (dialog.ShowDialog() == true)
                        this.Opacity = 1.0;
                }
            }
            // in case of error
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
