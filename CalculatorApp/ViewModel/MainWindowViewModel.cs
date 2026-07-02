using CalculatorApp.Model;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows.Input;

namespace CalculatorApp.ViewModel
{
      internal class MainWindowViewModel
      {
            #region Private Fields

            private string _resultsDisplay;

            #endregion


            #region Commands

            public ICommand ClearResultsDisplay { get => new RelayCommand(ClearResultsDisplayExecute, ClearResultsDisplayCanExecute); }

            private bool ClearResultsDisplayCanExecute()
            {
                  if (ResultsDisplay == null || ResultsDisplay == string.Empty)
                  {
                        return false;
                  }
                  else
                  {
                        return true;
                  }
            }

            private void ClearResultsDisplayExecute()
            {
                  ResultsDisplay = "";
            }

            #endregion

            #region Properties

            public string ResultsDisplay
            {
                  get { return _resultsDisplay; }

                  set { _resultsDisplay = value; }
            }
            #endregion

      }
}
