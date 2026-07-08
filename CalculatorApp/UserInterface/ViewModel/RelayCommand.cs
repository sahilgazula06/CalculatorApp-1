using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace CalculatorApp.UserInterface.ViewModel
{
      /// <summary>
      /// A class whose sole purpose is to relay its functionality to other objects by invoking delegates.
      /// </summary>
      /// <seealso cref="CommunityToolkit.Mvvm.Input.RelayCommand" />
      /// <seealso cref="ICommand" />
      public class RelayCommand : ICommand
      {
            #region Variables & Objects

            /// <summary>
            /// Member that holds the function to be called when ICommand.CanExecute() is called.
            /// </summary>
            private readonly Func<bool> _canExecute = null;

            /// <summary>
            /// Member that holds the ct relayCommand used behind the scenes
            /// </summary>
            private CommunityToolkit.Mvvm.Input.RelayCommand _relayCommand;

            #endregion

            #region Properties

            /// <summary>
            /// Property that keeps track of whether this command is currently being executed
            /// </summary>
            public bool IsRunning { get; set; }

            #endregion

            #region ICommand implementation

            /// <summary>
            /// Implements ICommand.CanExecute().
            /// </summary>
            /// <param name="parameter">Specifies data used by the command.</param>
            /// <returns>bool, true if the command can be executed, false otherwise.</returns>
            [DebuggerStepThrough]
            public bool CanExecute(object parameter)
            {
                  return _canExecute == null || _canExecute();
            }

            /// <summary>
            /// Implements ICommand.CanExecuteChanged event.
            /// </summary>
            public event EventHandler CanExecuteChanged
            {
                  add { CommandManager.RequerySuggested += value; }
                  remove { CommandManager.RequerySuggested -= value; }
            }

            /// <summary>
            /// Implements ICommand.Execute() method.
            /// </summary>
            /// <param name="parameter">Specifies data used by the command.</param>
            public void Execute(object parameter)
            {
                  try
                  {
                        IsRunning = true;
                        _relayCommand.Execute(parameter);
                  }
                  catch (Exception e)
                  {
                        if (e is System.Reflection.TargetInvocationException)
                        {
                              MessageBox.Show($"Error running command: {e.InnerException.Message}", null, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.None, System.Windows.MessageBoxResult.OK);
                        }
                        else
                        {
                              MessageBox.Show($"Error running command: {e.Message}", null, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.None, System.Windows.MessageBoxResult.OK);
                        }
                  }
                  finally
                  {
                        IsRunning = false;
                  }
            }

            #endregion

            #region Construction

            /// <summary>
            /// Initializes a new instance of the RelayCommand class that
            /// can always execute.
            /// </summary>
            /// <param name="execute">The execution logic. IMPORTANT: If the action causes a closure,
            /// you must set keepTargetAlive to true to avoid side effects.</param>
            public RelayCommand(Action execute)
            {
                  if (execute == null)
                        throw new ArgumentNullException("execute");

                  _relayCommand = new CommunityToolkit.Mvvm.Input.RelayCommand(execute);
            }

            /// <summary>
            /// Initializes a new instance of the RelayCommand class.
            /// </summary>
            /// <param name="execute">The execution logic. IMPORTANT: If the action causes a closure,
            /// you must set keepTargetAlive to true to avoid side effects.</param>
            /// <param name="canExecute">The execution status logic.  IMPORTANT: If the func causes a closure,
            /// you must set keepTargetAlive to true to avoid side effects.</param>
            /// <param name="userActivityLogMessage">The message to log in the activity log when this command is executed.</param>
            public RelayCommand(Action execute, Func<bool> canExecute) : this(execute)
            {
                  _canExecute = canExecute;
            }

            #endregion
      }

      /// <summary>
      /// A class whose sole purpose is to relay its functionality to other objects by invoking delegates.
      /// </summary>
      /// <typeparam name="T">The parameter type for the relay command</typeparam>
      /// <seealso cref="CommunityToolkit.Mvvm.Input.RelayCommand{T}" />
      /// <seealso cref="ICommand" />
      public class RelayCommand<T> : ICommand
      {
            #region Variables & Objects

            /// <summary>
            /// Member that holds the function to be called when ICommand.CanExecute() is called.
            /// </summary>
            private readonly Func<T, bool> _canExecute = null;

            /// <summary>
            /// Member that holds the ct relayCommand used behind the scenes
            /// </summary>
            private CommunityToolkit.Mvvm.Input.RelayCommand<T> _relayCommand;

            /// <summary>
            /// Member that hold the target site of the command to be used by the activity log
            /// </summary>
            private readonly string _targetSite;

            #endregion

            #region Properties

            /// <summary>
            /// Property that keeps track of whether this command is currently being executed
            /// </summary>
            public bool IsRunning { get; set; }

            #endregion

            #region ICommand implementation

            /// <summary>
            /// Implements ICommand.CanExecute().
            /// </summary>
            /// <param name="parameter">Specifies data used by the command.</param>
            /// <returns>bool, true if the command can be executed, false otherwise.</returns>
            [DebuggerStepThrough]
            public bool CanExecute(object parameter)
            {
                  // Depending on the order in which the Command and CommandParameter were declared, null will always be provided during construction.
                  // If the generic type is not a class type, this will cause an error in this scope, which the debugger skips.
                  // Check for this and return false. When the CommandParameter is fetched, CanExecute will be called again with normal results.
                  if (typeof(T).IsValueType && parameter == null)
                        return false;

                  return _canExecute == null ? true : _canExecute((T)parameter);
            }

            /// <summary>
            /// Implements ICommand.CanExecuteChanged event.
            /// </summary>
            public event EventHandler CanExecuteChanged
            {
                  add { CommandManager.RequerySuggested += value; }
                  remove { CommandManager.RequerySuggested -= value; }
            }

            /// <summary>
            /// Defines the method to be called when the command is invoked.
            /// </summary>
            /// <param name="parameter">Data used by the command. If the command does not require data
            /// to be passed, this object can be set to a null reference</param>
            public void Execute(object parameter)
            {
                  try
                  {
                        IsRunning = true;
                        _relayCommand.Execute(parameter);
                  }
                  catch (Exception e)
                  {
                        if (e is System.Reflection.TargetInvocationException)
                        {
                              MessageBox.Show($"Error running command: {e.InnerException.Message}", null, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.None, System.Windows.MessageBoxResult.OK);
                        }
                        else
                        {
                              MessageBox.Show($"Error running command: {e.Message}", null, System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.None, System.Windows.MessageBoxResult.OK);
                        }
                  }
                  finally
                  {
                        IsRunning = false;
                  }
            }

            #endregion

            #region Construction


            /// <summary>
            /// Initializes a new instance of the RelayCommand class that
            /// can always execute.
            /// </summary>
            /// <param name="execute">The execution logic. IMPORTANT: If the action causes a closure,
            /// you must set keepTargetAlive to true to avoid side effects.</param>
            public RelayCommand(Action<T> execute)
            {
                  if (execute == null)
                        throw new ArgumentNullException("execute");

                  // Use reflection to find out which command this is (for logging)
                  var frame = new StackFrame(1);
                  var method = frame.GetMethod();
                  var type = method.DeclaringType;
                  var name = method.Name;

                  _targetSite = $"{type?.FullName ?? "<unknown>"}.{name}";

                  _relayCommand = new CommunityToolkit.Mvvm.Input.RelayCommand<T>(execute);
            }

            /// <summary>
            /// Initializes a new instance of the RelayCommand class.
            /// </summary>
            /// <param name="execute">The execution logic. IMPORTANT: If the action causes a closure,
            /// you must set keepTargetAlive to true to avoid side effects.</param>
            /// <param name="canExecute">The execution status logic.  IMPORTANT: If the func causes a closure,
            /// you must set keepTargetAlive to true to avoid side effects.</param>
            public RelayCommand(Action<T> execute, Func<T, bool> canExecute) : this(execute)
            {
                  // Use reflection to find out which command this is (for logging)
                  var frame = new StackFrame(1);
                  var method = frame.GetMethod();
                  var type = method.DeclaringType;
                  var name = method.Name;

                  _targetSite = $"{type?.FullName ?? "<unknown>"}.{name}";

                  _canExecute = canExecute;
            }

            #endregion
      }
}
