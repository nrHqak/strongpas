using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace PassGuard
{
    public enum PasswordStrength
    {
        Weak,
        Medium,
        Strong
    }

    public class PasswordService
    {
        private readonly Random _random = new Random();

        public PasswordStrength EvaluateStrength(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return PasswordStrength.Weak;
            }

            int score = 0;

            if (password.Length >= 8) score++;
            if (password.Length >= 12) score++;
            if (Regex.IsMatch(password, "[A-Z]")) score++;
            if (Regex.IsMatch(password, "[0-9]")) score++;
            if (Regex.IsMatch(password, "[^a-zA-Z0-9]")) score++;

            if (score >= 5) return PasswordStrength.Strong;
            if (score >= 3) return PasswordStrength.Medium;
            return PasswordStrength.Weak;
        }

        public string GeneratePassword(int length, bool useLetters, bool useDigits, bool useSymbols)
        {
            if (length <= 0)
            {
                throw new ArgumentException("Длина пароля должна быть больше 0.");
            }

            var pools = new List<string>();
            if (useLetters) pools.Add("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz");
            if (useDigits) pools.Add("0123456789");
            if (useSymbols) pools.Add("!@#$%^&*()-_=+[]{};:,.<>?/\\|");

            if (!pools.Any())
            {
                throw new InvalidOperationException("Выберите хотя бы один набор символов.");
            }

            var allChars = string.Concat(pools);
            var sb = new StringBuilder(length);

            foreach (var pool in pools)
            {
                sb.Append(pool[_random.Next(pool.Length)]);
            }

            while (sb.Length < length)
            {
                sb.Append(allChars[_random.Next(allChars.Length)]);
            }

            return new string(sb.ToString().OrderBy(_ => _random.Next()).Take(length).ToArray());
        }
    }
}
