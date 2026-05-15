using System;
using System.Windows.Input;

namespace QuanLyPhongTro.Helpers
{
    /// <summary>
    /// RelayCommand — ICommand chuẩn cho MVVM. Chương 3 (3.3.2)
    /// Hỗ trợ: Execute, CanExecute, NotifyCanExecuteChanged
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute    = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>Overload tiện lợi không cần parameter</summary>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
            : this(_ => execute(), canExecute == null ? null : _ => canExecute()) { }

        /// <summary>Overload cho async — fire-and-forget an toàn</summary>
        public RelayCommand(Func<object?, Task> execute, Func<object?, bool>? canExecute = null)
            : this(p => { _ = execute(p); }, canExecute) { }

        public RelayCommand(Func<Task> execute, Func<bool>? canExecute = null)
            : this(async _ => await execute(), canExecute == null ? null : _ => canExecute()) { }

        public event EventHandler? CanExecuteChanged
        {
            add    => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
        public void Execute(object? parameter) => _execute(parameter);

        /// <summary>Buộc WPF kiểm tra lại CanExecute cho tất cả ICommand</summary>
        public void NotifyCanExecuteChanged()
            => CommandManager.InvalidateRequerySuggested();

        /// <summary>Alias</summary>
        public void RaiseCanExecuteChanged() => NotifyCanExecuteChanged();
    }
}
