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
        public enum IconType
        {
            Information,
            Error,
            Question,
            Progress
        }

        public enum ButtonType
        {
            Ok,
            OkCancel,
            CancelExit,
            NoButton
        }

        public ConfirmCloseWindow(string title, string message, IconType iconType, ButtonType buttonType, bool dragPanel)
        {
            InitializeComponent();

            TitleTextBox.Text = title;
            MessageTextBox.Text = message;

            switch (iconType)
            {
                case IconType.Information:
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.InfoCircleOutline;
                    IconInf.Foreground = Brushes.Blue;
                    break;
                case IconType.Error:
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.ErrorOutline;
                    IconInf.Foreground = Brushes.Red;
                    break;
                case IconType.Question:
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.QuestionMarkCircleOutline;
                    IconInf.Foreground = Brushes.Gray;
                    break;
                case IconType.Progress:
                    IconInf.Kind = MaterialDesignThemes.Wpf.PackIconKind.ProgressDownload;
                    IconInf.Foreground = Brushes.Gray;
                    break;
            }

            switch (buttonType)
            {
                case ButtonType.Ok:
                    ConfirmBtn.Content = "ОК";
                    CancelBtn.Visibility = Visibility.Collapsed;
                    break;
                case ButtonType.OkCancel:
                    ConfirmBtn.Content = "ОК";
                    CancelBtn.Content = "Отмена";
                    break;
                case ButtonType.CancelExit:
                    ConfirmBtn.Content = "Отмена";
                    CancelBtn.Content = "Выйти";
                    break;
                case ButtonType.NoButton:
                    ConfirmBtn.Visibility = Visibility.Collapsed;
                    CancelBtn.Visibility = Visibility.Collapsed;
                    break;
            }

            if (!dragPanel)
                DragPanel.Visibility = Visibility.Collapsed;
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
