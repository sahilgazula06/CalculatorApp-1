using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace CalculatorApp.UserInterface.ViewModel
{

      /// <summary>
      /// ViewModel for the MainWindow of the <see cref="CalculatorApp"/> application.
      /// </summary>
      public class MainWindowViewModel : ObservableObject
      {
            #region Constants

            private const string AdditionCommandParameter = "add";
            private const string SubtractionCommandParameter = "subtract";
            private const string MultiplicationCommandParameter = "multiply";
            private const string DivisionCommandParameter = "divide";
            private const char AdditionSymbol = '+';
            private const char SubtractionSymbol = '-';
            private const char MultiplicationSymbol = 'x';
            private const char DivisionSymbol = '/';

            #endregion

            #region Private Fields

            //TODO: Make cursor position movable
            //private int _positionIndicatorIndex = 0;

            private string _activeCalculation = string.Empty;
            private bool _activeCalculationEquated = false;
            private readonly List<string> _parsedActiveCalculation = new List<string>();
            private readonly List<string> _calculationHistory = new List<string>();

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
            public string PreviousCalculation
            {
                  get
                  {
                        return _calculationHistory.Count == 0 ? string.Empty : _calculationHistory[_calculationHistory.Count - 1];
                  }

                  set
                  {
                        string previousCalculation = _calculationHistory[_calculationHistory.Count - 1];
                        SetProperty(ref previousCalculation, value);
                  }
            }


            /// <summary>
            /// List of previous calculations.
            /// </summary>
            /// TODO: Update for History Window and figure out how binding a List to an item control works.
            public List<string> CalculationHistory
            {
                  get
                  {
                        return _calculationHistory;
                  }
            }
            #endregion

            #region Private Methods

            private void ClearActiveCalculationDisplay()
            {
                  ActiveCalculation = string.Empty;
            }

            private void RemoveLastCharacter()
            {
                  if (ActiveCalculation.Last() == ' ')
                  {
                        ActiveCalculation = ActiveCalculation.Remove(ActiveCalculation.Length - 3);
                  }
                  else
                  {
                        ActiveCalculation = ActiveCalculation.Remove(ActiveCalculation.Length - 1);
                  }
            }

            private bool ClearButtonCanExecute()
            {
                  return ActiveCalculation != string.Empty;
            }

            private void AddDigitToActiveCalculationString(string digitInput)
            {
                  if (_activeCalculationEquated)
                  {
                        ClearActiveCalculationDisplay();
                        _activeCalculationEquated = false;
                  }

                  ActiveCalculation += digitInput;

                  //TODO: Add formatting and CanExecute logic based for Digit Press
            }

            private void AddOperatorToActiveCalculationString(string operatorInput)
            {
                  switch (operatorInput.ToLower().Trim())
                  {
                        case AdditionCommandParameter:
                              ActiveCalculation += " " + AdditionSymbol + " ";
                              break;
                        case SubtractionCommandParameter:
                              ActiveCalculation += " " + SubtractionSymbol + " ";
                              break;
                        case MultiplicationCommandParameter:
                              ActiveCalculation += " " + MultiplicationSymbol + " ";
                              break;
                        case DivisionCommandParameter:
                              ActiveCalculation += " " + DivisionSymbol + " ";
                              break;
                  }
                  _activeCalculationEquated = false;
            }

            private void EquateActiveCalculation()
            {
                  /*
                   * 1.25 + 20.35 / 50.2002 - 2 + 2 / 1
                   * 
                   * Operators                         = [+, /, -, +, / ]
                   * Operator Indices                  = [5, 13, 23, 27, 31]
                   * 
                   * First Pass (Divide and Multiply)  = [+, -, +]
                   * First Pass Operator Indices       = [5, 23, 27]
                   * 
                   * Second Pass (Add and Subtract)    = []
                   * Second Pass Operator Indices      = []
                   */

                  //TODO: Use do while loop and break / continue to fix logic.


                  ParseInputString();

                  double result = 0;

                  do
                  {
                        if (_parsedActiveCalculation.Contains(DivisionSymbol.ToString()))
                        {
                              int operatorIndex = _parsedActiveCalculation.IndexOf(DivisionSymbol.ToString());

                              if (double.TryParse(_parsedActiveCalculation[operatorIndex - 1], out double leftNum) && double.TryParse(_parsedActiveCalculation[operatorIndex + 1], out double rightNum))
                              {
                                    result = leftNum / rightNum;
                                    _parsedActiveCalculation.RemoveRange(operatorIndex - 1, 3);
                                    _parsedActiveCalculation.Insert(operatorIndex - 1, result.ToString());
                              }
                              else { throw new Exception("Unexpected error during division operation."); }
                              continue;
                        }
                        else if (_parsedActiveCalculation.Contains(MultiplicationSymbol.ToString()))
                        {
                              int operatorIndex = _parsedActiveCalculation.IndexOf(MultiplicationSymbol.ToString());
                              if (double.TryParse(_parsedActiveCalculation[operatorIndex - 1], out double leftNum) && double.TryParse(_parsedActiveCalculation[operatorIndex + 1], out double rightNum))
                              {
                                    result = leftNum * rightNum;
                                    _parsedActiveCalculation.RemoveRange(operatorIndex - 1, 3);
                                    _parsedActiveCalculation.Insert(operatorIndex - 1, result.ToString());
                              }
                              else { throw new Exception("Unexpected error during multiplication operation."); }
                              continue;
                        }
                        else if (_parsedActiveCalculation.Contains(AdditionSymbol.ToString()))
                        {
                              int operatorIndex = _parsedActiveCalculation.IndexOf(AdditionSymbol.ToString());
                              if (double.TryParse(_parsedActiveCalculation[operatorIndex - 1], out double leftNum) && double.TryParse(_parsedActiveCalculation[operatorIndex + 1], out double rightNum))
                              {
                                    result = leftNum + rightNum;
                                    _parsedActiveCalculation.RemoveRange(operatorIndex - 1, 3);
                                    _parsedActiveCalculation.Insert(operatorIndex - 1, result.ToString());
                              }
                              else { throw new Exception("Unexpected error during addition operation."); }
                              continue;
                        }

                  } while (_parsedActiveCalculation.Count > 1);

                  string historicCalculationFormat = ActiveCalculation + $" = {result}";
                  _calculationHistory.Add(historicCalculationFormat);
                  ActiveCalculation = result.ToString();
                  _activeCalculationEquated = true;
            }

            // 1.25 + 20.35 / 50.2002 - 2 + 2 / 1
            private void ParseInputString()
            {
                  _parsedActiveCalculation.Clear();
                  string editedActiveCalculation = ActiveCalculation + "E"; // Added 'E' to signify end of string.
                  string currentNumber = string.Empty;

                  foreach (char c in editedActiveCalculation)
                  {
                        if (c == ' ') { continue; }

                        else if (int.TryParse(c.ToString(), out _) || c == '.' || (c == '-' && string.IsNullOrEmpty(currentNumber)))
                        {
                              currentNumber += c;
                              continue;
                        }

                        else if (c == AdditionSymbol || c == MultiplicationSymbol || c == DivisionSymbol || c == SubtractionSymbol) //TODO: Add support for parentheses
                        {
                              if (double.TryParse(currentNumber, out _) && c != '-')
                              {
                                    _parsedActiveCalculation.Add(currentNumber);
                                    currentNumber = string.Empty;
                                    _parsedActiveCalculation.Add(c.ToString());
                              }

                              else if (double.TryParse(currentNumber, out _) && c == '-')
                              {

                                    _parsedActiveCalculation.Add(currentNumber);
                                    currentNumber = string.Empty;
                                    _parsedActiveCalculation.Add("+");

                                    currentNumber += c;
                                    continue;
                              }


                              else { throw new Exception("Invalid input string. Current number could not be parsed to double."); }
                        }

                        else if (c == 'E' && double.TryParse(currentNumber, out _)) { _parsedActiveCalculation.Add(currentNumber); }
                  }
            }


            /*private List<string> SubdivideInputStringByParentheses(string input)
            {
                  List<string> subdividedInput = new List<string>();

                  do
                  {
                        if(input.Contains('(') && input.Contains(')'))
                        {
                              ;
                        }
                        else
                        {
                              subdividedInput.Add(input);
                              break;
                        }

                        int startIndex = input.IndexOf('(');
                        int endIndex = input.IndexOf(')');
                        subdividedInput.Add(input.Substring(startIndex + 1, endIndex - startIndex - 1));
                        input = input.Remove(startIndex, endIndex - startIndex + 1);

                  } while (input.IndexOf('(') != -1);

                  return;
            }*/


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
