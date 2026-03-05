using System.Text.RegularExpressions;

namespace SafeVault.API.Security
{
    public static class InputValidator
    {
        public static bool IsValidEmail(string email)
        {
            var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool ContainsSqlInjection(string input)
        {
            string[] patterns =
            {
                "--", ";--", ";", "/*", "*/",
                "@@", "char", "nchar", "varchar",
                "alter", "drop", "select", "insert", "delete"
            };

            foreach (var pattern in patterns)
            {
                if (input.ToLower().Contains(pattern))
                    return true;
            }

            return false;
        }
    }
}