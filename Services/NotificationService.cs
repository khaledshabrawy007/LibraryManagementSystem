using System;

namespace LibraryManagementSystem.Services
{
    public class NotificationService
    {
        // Event for notifications
        public event Action<string>? OnNotify; 

        public void Notify(string message)
        {
            OnNotify?.Invoke(message); // trigger all subscribers
        }
    }
}