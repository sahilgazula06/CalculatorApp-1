using CommunityToolkit.Mvvm.ComponentModel;
using System.Threading;
using System.Windows.Input;

namespace CalculatorApp.ViewModel
{
      internal class MainWindowViewModel : ObservableObject
      {
            #region Private Fields

            private string _activeCalculationDisplay;
            private RelayCommand _clearActiveCalculationDisplay;
            #endregion

            #region Commands


            public ICommand ClearActiveCalculationDisplay => _clearActiveCalculationDisplay ?? (_clearActiveCalculationDisplay = new RelayCommand(ClearActiveCalculationDisplayExecute, ClearActiveCalculationDisplayCanExecute));

            private bool ClearActiveCalculationDisplayCanExecute()
            {
                  if (ActiveCalculationDisplay == null || ActiveCalculationDisplay == string.Empty)
                  {
                        return false;
                  }
                  else
                  {
                        return true;
                  }
            }

            private void ClearActiveCalculationDisplayExecute()
            {
                  ActiveCalculationDisplay = "";
            }

            #endregion

            #region Properties

            public string ActiveCalculationDisplay
            {
                  get { return _activeCalculationDisplay; }

                  set
                  {
                        SetProperty(ref _activeCalculationDisplay, value);
                  }
            }

            public ICommand OpenHistory => new RelayCommand(OpenHistoryExecute);

            private void OpenHistoryExecute()
            {
                  /* Implement the logic to open the history window or display history
                   * Make it a dockable window that can be opened and closed -> Make button Text change accordingly */
            }

            #endregion

      }
}
