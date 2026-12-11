using System;
using System.IO;
using BloodDonateManagement.Models;

namespace BloodDonateManagement.Services
{
    public static class AppLogger
    {
        private static readonly object LockObj = new();
        private static string _logDirectory = "Logs";

        public static void Initialize(string? logPath = null)
        {
            if (!string.IsNullOrWhiteSpace(logPath))
            {
                _logDirectory = logPath;
            }

            try
            {
                if (!Directory.Exists(_logDirectory))
                {
                    Directory.CreateDirectory(_logDirectory);
                }
            }
            catch
            {
                // Fallback to local Logs folder
                _logDirectory = "Logs";
                if (!Directory.Exists(_logDirectory))
                {
                    Directory.CreateDirectory(_logDirectory);
                }
            }
        }

        public static void LogAction(string action, string module, string recordInfo, string? details = null)
        {
            var user = CurrentUserSession.Instance?.TenDangNhap ?? "System";
            var logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | User: {user} | Action: {action} | Module: {module} | Record: {recordInfo}";
            if (!string.IsNullOrWhiteSpace(details))
            {
                logMessage += $" | Details: {details}";
            }

            WriteToFile("activity", logMessage);
        }

        public static void LogException(Exception ex, string? context = null)
        {
            var user = CurrentUserSession.Instance?.TenDangNhap ?? "System";
            var logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | User: {user} | Context: {context ?? "N/A"} | Error: {ex.Message}\nStackTrace:\n{ex.StackTrace}\n" + new string('-', 80);

            WriteToFile("errors", logMessage);
        }

        private static void WriteToFile(string category, string message)
        {
            try
            {
                lock (LockObj)
                {
                    if (!Directory.Exists(_logDirectory))
                    {
                        Directory.CreateDirectory(_logDirectory);
                    }

                    var fileName = $"{category}_{DateTime.Now:yyyyMMdd}.log";
                    var filePath = Path.Combine(_logDirectory, fileName);

                    File.AppendAllText(filePath, message + Environment.NewLine);
                }
            }
            catch
            {
                // Ignore logger disk errors to prevent crashing application
            }
        }
    }
}
