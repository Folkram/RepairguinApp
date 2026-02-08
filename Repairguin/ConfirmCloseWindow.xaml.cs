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
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class ConfirmCloseWindow : Window
    {
        // default dialog window
        public ConfirmCloseWindow()
        {
            InitializeComponent();
        }

        // custom dialog window
        public ConfirmCloseWindow(string title, string message, bool okBtn, bool inf)
        {
            InitializeComponent();

            TitleTextBox.Text = title;
            MessageTextBox.Text = message;

            if (okBtn)
            {
                ExtBtn.Visibility = Visibility.Collapsed;
                CancelBtn.Content = "OK";
            }
            if (inf)
                IconInf.Foreground = Brushes.OrangeRed;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void Card_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
                this.DragMove();
        }
    }
}
