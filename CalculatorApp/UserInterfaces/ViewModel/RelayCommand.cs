using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

namespace CalculatorApp.ViewModel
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
}
