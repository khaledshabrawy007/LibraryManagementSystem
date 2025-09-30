using System;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Utils
{
    public class Logger
    {
        public void SubscribeToNotifications(NotificationService notificationService)
        {
            notificationService.OnNotify += LogNotification;
        }

        public void SubscribeToLibraryEvents(LibraryService libraryService)
        {
            libraryService.OnBorrowed += LogAction;
            libraryService.OnReturned += LogAction;
            libraryService.OnReserved += LogAction;
            libraryService.OnFulfilled += LogAction;
        }

        private void LogNotification(string message)
        {
            Console.WriteLine($"[NOTIFICATION] {DateTime.Now}: {message}");
        }

        private void LogAction(string message)
        {
            Console.WriteLine($"[ACTION] {DateTime.Now}: {message}");
        }
    }
}