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
        private int CountAttempt { get; set; } // count of login attempt
        private Users LoginUser {  get; set; } // user entry from database
        private ConfirmCloseWindow LoadingDB { get; set; } // message at first database connection
        private string Login {  get; set; } // input login
        private string Password { get; set; } // input password

        public LoginWindow()
        {
            InitializeComponent();
            FirstTry = true;
        }

        // check input data and find entry
        private async void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            // get input data
            Login = LoginTextBox.Text;
            Password = PasswordBox.Password;

            // try to connect to database
            try
            {
                // message
                if (FirstTry)
                {
                    // create message at first database connection
                    LoadingDB = new DIalogBuilder()
                        .SetTitle("Подключение к базе данных...")
                        .SetMessage("Первое подключение может занять несколько секунд")
                        .SetIcon(IconType.Progress)
                        .WithButtons(ButtonType.NoButton)
                        .OwnerWindow(this)
                        .Build();

                    this.Opacity = 0.5; // blackout active window
                    LoadingDB.Show();
                    FirstTry = false;
                }

                // connect to database
                bool isAuthenticated = await Task.Run(() =>
                {
                    // search for entry by user login
                    // if entry by login not found -> null
                    LoginUser = RepairguinEntities.GetContext().Users.Where(u => u.Login == Login).FirstOrDefault();
                    System.Threading.Thread.Sleep(500); // 0.5 s delay 

                    return true;
                });

                LoadingDB.Close();
                this.Opacity = 1; // back to normal

                // if entry found successfully
                if (LoginUser != null)
                {
                    // if attempts >= 3 -> block user 
                    if (CountAttempt >= 3)
                    {
                        LoginUser.IsBlocked = true;
                        LoginUser.UpdatedAt = DateTime.Now;
                        RepairguinEntities.GetContext().SaveChanges();
                    }

                    if (LoginUser.IsBlocked == true)
                    {
                        // create blocking message
                        ConfirmCloseWindow blockMessage = new DIalogBuilder()
                            .SetTitle("Вы были заблокированы")
                            .SetMessage("Для разблокировки обратитесь к администратору")
                            .SetIcon(IconType.Error)
                            .WithButtons(ButtonType.Ok)
                            .OwnerWindow(this)
                            .Build();

                        this.Opacity = 0.5;
                        if (blockMessage.ShowDialog() == true)
                        {
                            this.Close();
                            Application.Current.Shutdown();
                            return;
                        }
                    }
                }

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
                else if (CountAttempt >= 3)
                {
                    // create exit message
                    ConfirmCloseWindow exit = new DIalogBuilder()
                        .SetTitle("Выход из системы...")
                        .SetMessage("Попытки для входа были исчерпаны")
                        .SetIcon(IconType.Error)
                        .OwnerWindow(this)
                        .Build();

                    this.Opacity = 0.5;
                    if (exit.ShowDialog() == true)
                        this.Close();
                }

                else
                {
                    // create error message
                    ConfirmCloseWindow dialog = new DIalogBuilder()
                        .SetTitle("Ошибка!")
                        .SetMessage($"Ошибка в логине или пароле! \nОсталось {3 - CountAttempt} попытки/а для входа")
                        .SetIcon(IconType.Error)
                        .OwnerWindow(this)
                        .Build();

                    this.Opacity = 0.5;
                    if (dialog.ShowDialog() == true)
                        this.Opacity = 1.0;

                    CountAttempt += 1; // increase count of attempt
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
            this.Opacity = 0.5; // blackout active window
            // create exit message
            ConfirmCloseWindow dialog = new DIalogBuilder()
                .SetTitle("Выход из системы")
                .SetMessage("Вы действительно хотите выйти?")
                .SetIcon(IconType.Question)
                .WithButtons(ButtonType.OkCancel)
                .OwnerWindow(this)
                .Build();

            // if click OK -> close window
            if (dialog.ShowDialog() == true)
                this.Close();
            else
                this.Opacity = 1.0; // back to normal
        }

        // login fill verification
        private void LoginTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // if login and password empty
            if (LoginTextBox.Text.Length == 0 || PasswordBox.Password.Length == 0)
                LoginBtn.IsEnabled = false;
            else
                LoginBtn.IsEnabled = true;
        }

        // password fill verification
        private void PasswordBox_PasswordChange(object sender, RoutedEventArgs e)
        {
            if (PasswordBox.Password.Length == 0 || LoginTextBox.Text.Length == 0)
                LoginBtn.IsEnabled = false;
            else
                LoginBtn.IsEnabled = true;
        }
    }
}
