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
                  Results_TextBox.Focus();
            }
      }
}
