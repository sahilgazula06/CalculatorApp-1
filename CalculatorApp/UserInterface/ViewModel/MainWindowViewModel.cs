using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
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

            private string _activeCalculation = string.Empty;

            private bool _activeCalculationEquated = false;
            private bool _decimalInCurrentNumber = false;
            private string _previousCalculation = string.Empty;
            //private readonly ObservableCollection<string> _calculationHistory = new ObservableCollection<string>();

            private RelayCommand _clearActiveCalculation;
            private RelayCommand _equateCalculation;
            private RelayCommand _removeLastCharacterFromActiveCalculation;
            private RelayCommand<string> _addDigitToActiveCalculation;
            private RelayCommand<string> _addOperatorToActiveCalculation;
            private ObservableCollection<string> _calculationHistory;

            #endregion

            #region Public Properties

            /// <summary>
            /// Clears <see cref="ActiveCalculation"/>
            /// </summary>
            public ICommand ClearActiveCalculation => _clearActiveCalculation ?? (_clearActiveCalculation = new RelayCommand(ClearActiveCalculationDisplay, ClearButtonCanExecute));
            /// <summary>
            /// Equate calculation (equals to)
            /// </summary>
            public ICommand EquateCalculation => _equateCalculation ?? (_equateCalculation = new RelayCommand(EquateActiveCalculation, AllowEquation));

            /// <summary>
            /// Adds a digit to the <see cref="ActiveCalculation"/> string.
            /// </summary>
            public ICommand AddDigitToActiveCalculation => _addDigitToActiveCalculation ?? (_addDigitToActiveCalculation = new RelayCommand<string>(AddDigitToActiveCalculationString, AllowSpecificInputs));

            /// <summary>
            /// Adds an operator to the <see cref="ActiveCalculation"/> string. Accepts "add", "subtract", "multiply" and "divide" as parameters.
            /// </summary>
            public ICommand AddOperatorToActiveCalculation => _addOperatorToActiveCalculation ?? (_addOperatorToActiveCalculation = new RelayCommand<string>(AddOperatorToActiveCalculationString, AllowOperator));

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
                  get { return _previousCalculation; }

                  set { SetProperty(ref _previousCalculation, value); }
            }


            /// <summary>
            /// List of previous calculations.
            /// </summary>
            /// TODO: Update for History Window and figure out how binding a List to an item control works.
            public ObservableCollection<string> CalculationHistory => _calculationHistory ?? (_calculationHistory = new ObservableCollection<string>());

            #endregion

            #region Private Methods

            private void ClearActiveCalculationDisplay()
            {
                  _decimalInCurrentNumber = false;
                  ActiveCalculation = string.Empty;
            }

            private void RemoveLastCharacter()
            {
                  if (ActiveCalculation.Last() == '.')
                  {
                        _decimalInCurrentNumber = false;
                  }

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
                  if(digitInput == ".") _decimalInCurrentNumber = true;
                  
                  if (_activeCalculationEquated)
                  {
                        ClearActiveCalculationDisplay();
                        _activeCalculationEquated = false;
                  }

                  ActiveCalculation += digitInput;
            }

            private bool AllowSpecificInputs(string digitInput)
            {
                  int activeCalculationLength = ActiveCalculation.Length;
                  if (digitInput == "." && (_decimalInCurrentNumber || string.IsNullOrEmpty(ActiveCalculation))) return false;
                  if (digitInput == "0" && (activeCalculationLength > 1 && ActiveCalculation[activeCalculationLength - 2].Equals('/'))) return false;

                  return true;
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
                              ActiveCalculation = $"{ActiveCalculation} {DivisionSymbol} ";
                              break;
                  }
                  _activeCalculationEquated = false;
            }

            private bool AllowOperator(string operatorSymbol)
            {
                  if (operatorSymbol.ToLower().Trim() == SubtractionCommandParameter && string.IsNullOrEmpty(ActiveCalculation))
                  {
                        return true;
                  }

                  return (!string.IsNullOrEmpty(ActiveCalculation) && (ActiveCalculation.Last() != ' '));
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


                  List<string> parsedActiveCalculation = ParseInputString(ActiveCalculation);

                  double result = 0;

                  do
                  {
                        if (parsedActiveCalculation.Contains(DivisionSymbol.ToString()))
                        {
                              int operatorIndex = parsedActiveCalculation.IndexOf(DivisionSymbol.ToString());

                              if (double.TryParse(parsedActiveCalculation[operatorIndex - 1], out double leftNum)
                               && double.TryParse(parsedActiveCalculation[operatorIndex + 1], out double rightNum))
                              {
                                    result = leftNum / rightNum;
                                    parsedActiveCalculation.RemoveRange(operatorIndex - 1, 3);
                                    parsedActiveCalculation.Insert(operatorIndex - 1, result.ToString());
                              }
                              else { throw new Exception("Unexpected error during division operation."); }
                              continue;
                        }
                        else if (parsedActiveCalculation.Contains(MultiplicationSymbol.ToString()))
                        {
                              int operatorIndex = parsedActiveCalculation.IndexOf(MultiplicationSymbol.ToString());
                              if (double.TryParse(parsedActiveCalculation[operatorIndex - 1], out double leftNum) && double.TryParse(parsedActiveCalculation[operatorIndex + 1], out double rightNum))
                              {
                                    result = leftNum * rightNum;
                                    parsedActiveCalculation.RemoveRange(operatorIndex - 1, 3);
                                    parsedActiveCalculation.Insert(operatorIndex - 1, result.ToString());
                              }
                              else { throw new Exception("Unexpected error during multiplication operation."); }
                              continue;
                        }
                        else if (parsedActiveCalculation.Contains(AdditionSymbol.ToString()))
                        {
                              int operatorIndex = parsedActiveCalculation.IndexOf(AdditionSymbol.ToString());
                              if (double.TryParse(parsedActiveCalculation[operatorIndex - 1], out double leftNum) && double.TryParse(parsedActiveCalculation[operatorIndex + 1], out double rightNum))
                              {
                                    result = leftNum + rightNum;
                                    parsedActiveCalculation.RemoveRange(operatorIndex - 1, 3);
                                    parsedActiveCalculation.Insert(operatorIndex - 1, result.ToString());
                              }
                              else { throw new Exception("Unexpected error during addition operation."); }
                              continue;
                        }

                  } while (parsedActiveCalculation.Count > 1);

                  PreviousCalculation = $"{ActiveCalculation} = {result}";
                  CalculationHistory.Add(PreviousCalculation.Insert(0,CalculationHistory.Count.ToString() + ") "));
                  ActiveCalculation = result.ToString();
                  _activeCalculationEquated = true;
            }

            private bool AllowEquation()
            {
                  if (string.IsNullOrEmpty(ActiveCalculation)) return false;
                  if (ActiveCalculation.Last() == ' ') return false;
                  if (double.TryParse(ActiveCalculation, out double _)) return false;
                  return true;
                  ; // TODO: Logic to check if last char is operator or not.
            }

            private static List<string> ParseInputString(string activeCalculation)
            {
                  var parsedActiveCalculation = new List<string>();
                  parsedActiveCalculation.Clear();
                  string editedActiveCalculation = activeCalculation + "E"; // Added 'E' to signify end of string.
                  string currentNumber = string.Empty;

                  foreach (char character in editedActiveCalculation)
                  {
                        if (character == ' ') { continue; }

                        else if (int.TryParse(character.ToString(), out _) || character == '.' || (character == '-' && string.IsNullOrEmpty(currentNumber)))
                        {
                              currentNumber += character;
                              continue;
                        }

                        else if (character == AdditionSymbol || character == MultiplicationSymbol || character == DivisionSymbol || character == SubtractionSymbol) //TODO: Add support for parentheses
                        {
                              if (double.TryParse(currentNumber, out _) && character != '-')
                              {
                                    parsedActiveCalculation.Add(currentNumber);
                                    currentNumber = string.Empty;
                                    parsedActiveCalculation.Add(character.ToString());
                              }

                              else if (double.TryParse(currentNumber, out _) && character == '-')
                              {

                                    parsedActiveCalculation.Add(currentNumber);
                                    currentNumber = string.Empty;
                                    parsedActiveCalculation.Add("+");

                                    currentNumber += character;
                                    continue;
                              }


                              else { throw new Exception("Invalid input string. Current number could not be parsed to double."); }
                        }

                        else if (character == 'E' && double.TryParse(currentNumber, out _)) { parsedActiveCalculation.Add(currentNumber); }
                  }

                  return parsedActiveCalculation;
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
