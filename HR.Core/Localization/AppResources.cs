namespace HR.Core.Localization
{
    // Centralized bilingual strings - extend with .resx for production
    public static class AppResources
    {
        public static string GetString(string key, string lang = "tr")
        {
            return lang switch
            {
                "en" => key switch
                {
                    "Welcome" => "Welcome to HR System",
                    "Employee" => "Employee",
                    "LeaveRequest" => "Leave Request",
                    _ => key
                },
                _ => key switch
                {
                    "Welcome" => "İK Sistemine Hoşgeldiniz",
                    "Employee" => "Personel",
                    "LeaveRequest" => "İzin Talebi",
                    _ => key
                }
            };
        }
    }
}