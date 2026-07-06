using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Threading;
using System.Windows.Documents;
using System.Windows.Input;

namespace CalculatorApp.ViewModel
{
      internal class MainWindowViewModel : ObservableObject
      {
            #region Private Fields

            private string _activeCalculation = "_";
            private int _positionIndicatorIndex = 0;
            private readonly List<string> _calculationHistory = new List<string>();
            private RelayCommand _clearActiveCalculation;
            private RelayCommand<string> _addCharacterToActiveCalculation;

            #endregion

            #region Public Properties

            /// <summary>
            /// Clears <see cref="ActiveCalculation"/>
            /// </summary>
            public ICommand ClearActiveCalculation => _clearActiveCalculation ?? (_clearActiveCalculation = new RelayCommand(ClearActiveCalculationDisplay, ClearButtonCanExecute));

            /// <summary>
            /// Adds a character to the <see cref="ActiveCalculation"/> string when a digit button is pressed.
            /// </summary>
            public ICommand AddInputToActiveCalculation => _addCharacterToActiveCalculation ?? (_addCharacterToActiveCalculation = new RelayCommand<string>(AddInputToActiveCalculationString));

            /// <summary>
            /// Active calculation that uses <see cref="ObservableObject.SetProperty{T}(ref T, T, string?)"/> notifies UI when changed.
            /// </summary>
            public string ActiveCalculation
            {
                  get { return _activeCalculation; }

                  set { SetProperty(ref _activeCalculation, value); }
            }

            /// <summary>
            /// Most recent calculation from the <see cref="CalculationHistory"/> list. Returns an empty string if there are no previous calculations.
            /// </summary>
            public string PreviousCalculation => _calculationHistory.Count == 0 ? "" : _calculationHistory[_calculationHistory.Count - 1];


            /// <summary>
            /// List of previous calculations.
            /// </summary>
            public List<string> CalculationHistory => _calculationHistory;

            #endregion

            #region Private Methods
            private void ClearActiveCalculationDisplay()
            {
                  ActiveCalculation = "_";
            }

            private bool ClearButtonCanExecute()
            {
                  return ActiveCalculation != "_";
            }

            private void AddInputToActiveCalculationString(string input)
            {
                  //TODO: Fix the logic. Need separate commands for operators, decimal, equalsTo, and more.
                  ActiveCalculation = ActiveCalculation.Replace("_", " ") + input + "_";
            }

            #endregion

            public ICommand OpenHistory => new RelayCommand(OpenHistoryExecute);

            private void OpenHistoryExecute()
            {
                  throw new NotImplementedException("OpenHistory Method to be implemented. New Dockable window and UI elements also to be developed.");

                  /* Implement the logic to open the history window or display history
                   * Make it a dockable window that can be opened and closed -> Make button Text change accordingly */
            }


      }
}
