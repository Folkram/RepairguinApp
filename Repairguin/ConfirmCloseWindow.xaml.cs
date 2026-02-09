using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Linq.Expressions;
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
        // icon types for message
        public enum IconType
        {
            Information,
            Error,
            Question,
            Progress
        }

        // count and type of buttons
        public enum ButtonType
        {
            Ok,
            OkCancel,
            NoButton
        }

        // create message
        public ConfirmCloseWindow(string title, string message, IconType iconType, ButtonType buttonType, bool dragPanel, Window owner)
        {
            InitializeComponent();
            TitleTextBox.Text = title;
            MessageTextBox.Text = message;

            // icon type and color
            switch (iconType)
            {
                case IconType.Information: // for information message
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.InfoCircleOutline;
                    IconInf.Foreground = Brushes.RoyalBlue;
                    break;
                case IconType.Error: // for error message
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.ErrorOutline;
                    IconInf.Foreground = Brushes.Red;
                    break;
                case IconType.Question: // for question message
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.QuestionMarkCircleOutline;
                    IconInf.Foreground = Brushes.Gray;
                    break;
                case IconType.Progress: // for download message
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.ProgressDownload;
                    IconInf.Foreground = Brushes.Gray;
                    break;
            }

            // buttons
            switch (buttonType)
            {
                case ButtonType.Ok: // one OK btn
                    ConfirmBtn.Content = "ОК";
                    CancelBtn.Visibility = Visibility.Collapsed;
                    break;
                case ButtonType.OkCancel: // OK and Cancel btns
                    ConfirmBtn.Content = "ОК";
                    CancelBtn.Content = "Отмена";
                    break;
                case ButtonType.NoButton: // no buttons
                    ConfirmBtn.Visibility = Visibility.Collapsed;
                    CancelBtn.Visibility = Visibility.Collapsed;
                    break;
            }

            if (!dragPanel) // collapse drag panel
                DragPanel.Visibility = Visibility.Collapsed;

            Owner = owner; // window where dialog will appear
        }

        // result of click Cancel btn
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        // result of click OK btn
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
