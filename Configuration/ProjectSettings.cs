using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MobleCalendar.Configuration
{
    internal static class ProjectSettings
    {
        private static readonly Lazy<Dictionary<string, string>> LocalValues = new(LoadLocalValues);

        public static string DatabaseConnectionString => GetRequired(
            "databaseConnectionString", "MOBLECALENDAR_DB_CONNECTION");

        public static string SmtpUsername => GetRequired("smtpUsername", "MOBLECALENDAR_SMTP_USERNAME");
        public static string SmtpPassword => GetRequired("smtpPassword", "MOBLECALENDAR_SMTP_PASSWORD");
        public static string SmtpFromAddress => GetRequired(
            "smtpFromAddress", "MOBLECALENDAR_SMTP_FROM_ADDRESS");

        private static string GetRequired(string key, string environmentVariable)
        {
            string? value = Environment.GetEnvironmentVariable(environmentVariable);
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            if (LocalValues.Value.TryGetValue(key, out value) && !string.IsNullOrWhiteSpace(value))
                return value;

            throw new InvalidOperationException(
                $"설정 '{key}'가 없습니다. local.settings.example.json을 local.settings.json으로 복사해 입력하거나 " +
                $"환경변수 {environmentVariable}를 지정하세요. docs/SETUP.md를 참고하세요.");
        }

        private static Dictionary<string, string> LoadLocalValues()
        {
            string path = Environment.GetEnvironmentVariable("MOBLECALENDAR_SETTINGS_FILE")
                ?? Path.Combine(AppContext.BaseDirectory, "local.settings.json");
            if (!File.Exists(path))
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            Dictionary<string, string>? values = JsonSerializer.Deserialize<Dictionary<string, string>>(
                File.ReadAllText(path));
            return values is null
                ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);
        }
    }
}
