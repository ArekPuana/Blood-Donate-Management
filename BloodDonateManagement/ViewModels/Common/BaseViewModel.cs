using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace BloodDonateManagement.ViewModels.Common
{
    public abstract class BaseViewModel : ObservableObject
    {
        private bool _isLoading;
        private string? _errorMessage;
        private string? _statusMessage;
        private string _title = string.Empty;
        private CancellationTokenSource? _statusCts;

        public BaseViewModel()
        {
            DismissStatusMessageCommand = new RelayCommand(DismissStatusMessage);
        }

        public ICommand DismissStatusMessageCommand { get; }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string? ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (SetProperty(ref _errorMessage, value))
                {
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        public bool HasError => !string.IsNullOrWhiteSpace(_errorMessage);

        public string? StatusMessage
        {
            get => _statusMessage;
            set
            {
                if (SetProperty(ref _statusMessage, value))
                {
                    if (!string.IsNullOrEmpty(value) && !_isLoading)
                    {
                        ScheduleStatusDismissal(3000);
                    }
                }
            }
        }

        public void ShowStatus(string message, int durationMs = 3000)
        {
            StatusMessage = message;
            ScheduleStatusDismissal(durationMs);
        }

        public void DismissStatusMessage()
        {
            _statusCts?.Cancel();
            _statusMessage = null;
            OnPropertyChanged(nameof(StatusMessage));
        }

        private void ScheduleStatusDismissal(int durationMs)
        {
            _statusCts?.Cancel();
            _statusCts?.Dispose();
            _statusCts = new CancellationTokenSource();
            var token = _statusCts.Token;

            Task.Delay(durationMs, token).ContinueWith(t =>
            {
                if (!t.IsCanceled)
                {
                    if (Application.Current != null)
                    {
                        Application.Current.Dispatcher.InvokeAsync(() =>
                        {
                            _statusMessage = null;
                            OnPropertyChanged(nameof(StatusMessage));
                        });
                    }
                    else
                    {
                        _statusMessage = null;
                        OnPropertyChanged(nameof(StatusMessage));
                    }
                }
            }, TaskScheduler.Default);
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private int _loadingCount = 0;
        private CancellationTokenSource? _debounceCts;

        protected void DebounceRunAsync(Func<Task> action, int delayMs = 220)
        {
            _debounceCts?.Cancel();
            _debounceCts?.Dispose();
            _debounceCts = new CancellationTokenSource();
            var token = _debounceCts.Token;

            Task.Delay(delayMs, token).ContinueWith(async t =>
            {
                if (!t.IsCanceled)
                {
                    if (Application.Current != null)
                    {
                        await Application.Current.Dispatcher.InvokeAsync(async () =>
                        {
                            if (!token.IsCancellationRequested)
                                await action();
                        });
                    }
                    else
                    {
                        await action();
                    }
                }
            }, TaskScheduler.Default);
        }

        protected async Task RunWithLoadingAsync(Func<Task> action, string? loadingMessage = null)
        {
            try
            {
                _loadingCount++;
                IsLoading = true;
                ErrorMessage = null;
                if (!string.IsNullOrEmpty(loadingMessage))
                {
                    _statusCts?.Cancel();
                    _statusMessage = loadingMessage;
                    OnPropertyChanged(nameof(StatusMessage));
                }

                await action();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
            }
            finally
            {
                _loadingCount--;
                if (_loadingCount <= 0)
                {
                    _loadingCount = 0;
                    IsLoading = false;

                    // Automatically dismiss the status message 3 seconds after loading finishes
                    if (!string.IsNullOrEmpty(_statusMessage))
                    {
                        ScheduleStatusDismissal(3000);
                    }
                }
            }
        }
    }
}
