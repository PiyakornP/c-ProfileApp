using System;
using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using ProjectC.Models;
using Microsoft.AspNetCore.Http;

namespace ProjectC.Services
{
    public static class InMemoryUserStore
    {
        private static ConcurrentDictionary<string, User> _users = new(); // username -> user
        private static ConcurrentDictionary<string, string> _sessions = new(); // sessionId -> username

        public static bool CreateUser(string username, string password, DateTime dob, string? profileImagePath)
        {
            if (_users.ContainsKey(username)) return false;
            var hash = HashPassword(password);
            var u = new User { Username = username, PasswordHash = hash, DateOfBirth = dob, ProfileImagePath = profileImagePath };
            return _users.TryAdd(username, u);
        }

        public static string? ValidateCredentialsAndCreateSession(string username, string password)
        {
            if (!_users.TryGetValue(username, out var user)) return null;
            if (!VerifyPassword(password, user.PasswordHash)) return null;
            var sessionId = Guid.NewGuid().ToString("N");
            _sessions[sessionId] = username;
            return sessionId;
        }

        public static User? GetUserBySessionId(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return null;
            if (!_sessions.TryGetValue(sessionId, out var username)) return null;
            if (!_users.TryGetValue(username, out var user)) return null;
            return user;
        }

        public static void RemoveSession(string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId)) return;
            _sessions.TryRemove(sessionId, out _);
        }

        private static string HashPassword(string password)
        {
            // PBKDF2 with RNG salt
            using var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[16];
            rng.GetBytes(salt);
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            byte[] hash = pbkdf2.GetBytes(32);
            var result = new byte[1 + 16 + 32];
            result[0] = 0; // format version
            Buffer.BlockCopy(salt, 0, result, 1, 16);
            Buffer.BlockCopy(hash, 0, result, 17, 32);
            return Convert.ToBase64String(result);
        }

        private static bool VerifyPassword(string password, string stored)
        {
            try
            {
                byte[] data = Convert.FromBase64String(stored);
                if (data.Length != 1 + 16 + 32) return false;
                byte version = data[0];
                byte[] salt = new byte[16];
                Buffer.BlockCopy(data, 1, salt, 0, 16);
                byte[] hash = new byte[32];
                Buffer.BlockCopy(data, 17, hash, 0, 32);
                using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
                byte[] attempt = pbkdf2.GetBytes(32);
                return CryptographicOperations.FixedTimeEquals(attempt, hash);
            }
            catch
            {
                return false;
            }
        }

    }
}