using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;

namespace VinoWpfApp.Services
{
    /// Types de notification disponibles
    public enum NotificationType
    {
        Success,
        Error,
        Warning
    }

    /// Représente une notification individuelle
    public class NotificationItem : INotifyPropertyChanged
    {
        private string? _message;
        private NotificationType _type;
        private bool _isClosing;

        public string Message
        {
            get => _message ?? string.Empty;
            set { _message = value; OnPropertyChanged(); }
        }

        public NotificationType Type
        {
            get => _type;
            set { 
                _type = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(BackgroundColor));
                OnPropertyChanged(nameof(Icon));
            }
        }

        public bool IsClosing
        {
            get => _isClosing;
            set { _isClosing = value; OnPropertyChanged(); }
        }

        public string Icon => Type switch
        {
            NotificationType.Success => "Check",
            NotificationType.Error => "AlertCircle",
            NotificationType.Warning => "Alert",
            _ => "Information"
        };

        public string BackgroundColor => Type switch
        {
            NotificationType.Success => "#4CAF50",  // Vert
            NotificationType.Error => "#E53935",    // Rouge
            NotificationType.Warning => "#FB8C00",  // orange
            _ => "#2196F3"
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    /// Service singleton pour gérer les notifications de l'application
    public class NotificationService : INotifyPropertyChanged
    {
        private static NotificationService? _instance;
        private static readonly object _lock = new object();

        /// Instance (singleton) du service
        public static NotificationService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        _instance ??= new NotificationService();
                    }
                }
                return _instance;
            }
        }

        private ObservableCollection<NotificationItem> _notifications = new ObservableCollection<NotificationItem>();
        
        /// Collection des notifications actives
        public ObservableCollection<NotificationItem> Notifications
        {
            get => _notifications;
            set { _notifications = value; OnPropertyChanged(); }
        }

        private NotificationService()
        {
        }

        /// Affiche une notification
        public void Show(string message, NotificationType type = NotificationType.Success, int durationMs = 3000)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var notification = new NotificationItem
                {
                    Message = message,
                    Type = type,
                    IsClosing = false
                };

                Notifications.Insert(0, notification);

                // Limiter à 4 notifications max
                while (Notifications.Count > 4)
                {
                    Notifications.RemoveAt(Notifications.Count - 1);
                }

                // Auto-fermeture après la durée spécifiée
                var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(durationMs) };
                timer.Tick += (s, e) =>
                {
                    timer.Stop();
                    notification.IsClosing = true;

                    // Retirer après l'animation de fade out
                    var removeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(300) };
                    removeTimer.Tick += (s2, e2) =>
                    {
                        removeTimer.Stop();
                        if (Notifications.Contains(notification))
                        {
                            Notifications.Remove(notification);
                        }
                    };
                    removeTimer.Start();
                };
                timer.Start();
            });
        }

        /// Affiche une notification de succès (vert)
        public void Success(string message, int durationMs = 3000)
            => Show(message, NotificationType.Success, durationMs);

        /// Affiche une notification d'erreur (rouge)
        public void Error(string message, int durationMs = 4000)
            => Show(message, NotificationType.Error, durationMs);

        /// Affiche une notification d'avertissement (orange)
        public void Warning(string message, int durationMs = 3500)
            => Show(message, NotificationType.Warning, durationMs);

        /// Efface toutes les notifications
        public void Clear()
        {
            Application.Current.Dispatcher.Invoke(() => Notifications.Clear());
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
