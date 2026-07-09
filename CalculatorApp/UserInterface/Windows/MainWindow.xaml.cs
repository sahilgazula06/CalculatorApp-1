using System.Windows;
using System.Windows.Controls;

namespace CalculatorApp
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

            private void OpenHistory(object sender, RoutedEventArgs e)
            {
                  HistoryPanel.Visibility = HistoryPanel.Visibility == Visibility.Visible ? Visibility.Hidden : Visibility.Visible;
            }
      }
}
