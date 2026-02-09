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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Repairguin
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Manager.MainFrame = MainFrame;
            Manager.ReturnBtn = ReturnBtn;
            ReturnBtn.Visibility = Visibility.Hidden;
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Opacity = 0.5;
            ConfirmCloseWindow confirm = new ConfirmCloseWindow("Выход из системы", "Вы действительно хотите выйти?", ConfirmCloseWindow.IconType.Question, ConfirmCloseWindow.ButtonType.CancelExit, true);
            confirm.Owner = this; // binding to current window

            if (confirm.ShowDialog() == true) 
                this.Close();
            else 
                this.Opacity = 1.0;
        }

        private void ReturnBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.GoBack();
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainFrame.CanGoBack)
                ReturnBtn.Visibility = Visibility.Visible;
            else
                ReturnBtn.Visibility = Visibility.Hidden;
        }
    }
}
