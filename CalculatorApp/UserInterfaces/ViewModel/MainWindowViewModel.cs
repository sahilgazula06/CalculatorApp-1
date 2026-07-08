using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Input;

namespace CalculatorApp.ViewModel
{
      internal class MainWindowViewModel : ObservableObject
      {
            #region Private Fields

            //TODO: Make cursor position movable
            //private int _positionIndicatorIndex = 0;

            private string _activeCalculation = string.Empty;
            private readonly List<string> _calculationHistory = new List<string>();
            private List<string> _activeCalculationOperators = new List<string>();
            private List<int> _activeCalculationOperatorIndices = new List<int>();

            private RelayCommand _clearActiveCalculation;
            private RelayCommand _equateCalculation;
            private RelayCommand _removeLastCharacterFromActiveCalculation;
            private RelayCommand<string> _addDigitToActiveCalculation;
            private RelayCommand<string> _addOperatorToActiveCalculation;

            #endregion

            #region Public Properties

            /// <summary>
            /// Clears <see cref="ActiveCalculation"/>
            /// </summary>
            public ICommand ClearActiveCalculation => _clearActiveCalculation ?? (_clearActiveCalculation = new RelayCommand(ClearActiveCalculationDisplay, ClearButtonCanExecute));
            /// <summary>
            /// Equate calculation (equals to)
            /// </summary>
            public ICommand EquateCalculation => _equateCalculation ?? (_equateCalculation = new RelayCommand(EquateActiveCalculation));

            /// <summary>
            /// Adds a digit to the <see cref="ActiveCalculation"/> string.
            /// </summary>
            public ICommand AddDigitToActiveCalculation => _addDigitToActiveCalculation ?? (_addDigitToActiveCalculation = new RelayCommand<string>(AddDigitToActiveCalculationString));

            /// <summary>
            /// Adds an operator to the <see cref="ActiveCalculation"/> string. Accepts "add", "subtract", "multiply" and "divide" as parameters.
            /// </summary>
            public ICommand AddOperatorToActiveCalculation => _addOperatorToActiveCalculation ?? (_addOperatorToActiveCalculation = new RelayCommand<string>(AddOperatorToActiveCalculationString));

            /// <summary>
            /// Backspace
            /// </summary>
            public ICommand RemoveLastCharacterFromActiveCalculation => _removeLastCharacterFromActiveCalculation ?? (_removeLastCharacterFromActiveCalculation = new RelayCommand(RemoveLastCharacter, ClearButtonCanExecute));

            /// <summary>
            /// Active calculation that uses <see cref="ObservableObject.SetProperty{T}(ref T, T, string?)"/> to notify UI when changed.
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
                  ActiveCalculation = "";
                  _activeCalculationOperators.Clear();
                  _activeCalculationOperatorIndices.Clear();
            }

            private void RemoveLastCharacter()
            {
                  if (ActiveCalculation.Last() == ' ')
                  {
                        ActiveCalculation = ActiveCalculation.Remove(ActiveCalculation.Length - 3);
                        _activeCalculationOperators.RemoveAt(_activeCalculationOperators.Count - 1);
                        _activeCalculationOperatorIndices.RemoveAt(_activeCalculationOperatorIndices.Count - 1);
                  }
                  else
                  {
                        ActiveCalculation = ActiveCalculation.Remove(ActiveCalculation.Length - 1);
                  }
            }

            private bool ClearButtonCanExecute()
            {
                  return ActiveCalculation != "";
            }

            private void AddInputToActiveCalculationString(string input)
            {
                  ActiveCalculation += input;
            }

            private void AddDigitToActiveCalculationString(string digitInput)
            {
                  AddInputToActiveCalculationString(digitInput);

                  //TODO: Add formatting and CanExecute logic based for Digit Press
            }

            private void AddOperatorToActiveCalculationString(string operatorInput)
            {

                  _activeCalculationOperators.Add(operatorInput.ToLower().Trim());
                  _activeCalculationOperatorIndices.Add(ActiveCalculation.Length + 1); //+1 to account for space before operator

                  switch (operatorInput.ToLower().Trim())
                  {
                        case "add":
                              AddInputToActiveCalculationString(" + ");
                              break;
                        case "subtract":
                              AddInputToActiveCalculationString(" - ");
                              break;
                        case "multiply":
                              AddInputToActiveCalculationString(" x ");
                              break;
                        case "divide":
                              AddInputToActiveCalculationString(" / ");
                              break;
                  }
            }

            //TODO: FIX THIS 
            private void EquateActiveCalculation()
            {
                  //Solving using PEMDAS. Sample Input : 1.25 + 20.35 / 50.2002 - 2 + 2 / 1;
                  //_activeCalculationOperators       = [+, /, -, +, / ]
                  //_activeCalculationOperatorIndices = [5, 13, 23, 27, 31]


                  //TODO: Use do while loop and break / continue to fix logic.


                  string newActiveCalculation = string.Empty; 

                  for (int i = 0; _activeCalculationOperatorIndices.Count != 0 ;)
                  {
                        double results = 0;

                        string currentOperator = _activeCalculationOperators[i];
                        int currentOperatorIndex = _activeCalculationOperatorIndices[i];

                        if (currentOperator == "divide" && !(currentOperatorIndex == 0 || currentOperatorIndex == _activeCalculationOperatorIndices.Count - 1))
                        {
                              double leftOfOperatorNum = 0;
                              double rightOfOperatorNum = 0;
                              //Needs to be wrapped in if statement to avoid OutOfIndexRange Exception
                              int previousOperatorIndex = _activeCalculationOperatorIndices[i - 1];
                              int nextOperatorIndex = _activeCalculationOperatorIndices[i + 1];

                              int leftOfOperatorNumLength = currentOperatorIndex - previousOperatorIndex - 1;
                              int rightOfOperatorNumLength = nextOperatorIndex - currentOperatorIndex - 1;

                              _ = double.TryParse(ActiveCalculation.Substring(previousOperatorIndex, leftOfOperatorNumLength).Trim(), out leftOfOperatorNum);
                              _ = double.TryParse(ActiveCalculation.Substring(currentOperatorIndex, rightOfOperatorNumLength).Trim(), out rightOfOperatorNum);

                              results = leftOfOperatorNum / rightOfOperatorNum;

                              newActiveCalculation = ActiveCalculation.Remove(previousOperatorIndex + 2, leftOfOperatorNumLength - 2);
                              newActiveCalculation = newActiveCalculation.Insert(previousOperatorIndex + 2, results.ToString());

                              _activeCalculationOperators.RemoveAt(i);
                              _activeCalculationOperatorIndices.RemoveAt(i);
                        }
                        else if (currentOperator == "divide" && currentOperatorIndex == 0 )
                        {

                        }
                        else if (currentOperator == "divide" && currentOperatorIndex == _activeCalculationOperatorIndices.Count - 1)
                        {

                        }

                  }

                  ActiveCalculation = newActiveCalculation;
                  _calculationHistory.Add(ActiveCalculation);
                  ClearActiveCalculationDisplay();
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
