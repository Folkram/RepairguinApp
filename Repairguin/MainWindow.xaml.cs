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
using static Repairguin.ConfirmCloseWindow;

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

        private void ReturnBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.GoBack(); // go to previous page
        }

        // check for previous page
        // show and hide return btn
        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (MainFrame.CanGoBack)
                ReturnBtn.Visibility = Visibility.Visible;
            else
                ReturnBtn.Visibility = Visibility.Hidden;
        }
    }
}
