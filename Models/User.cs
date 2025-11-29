using System;

namespace ProjectC.Models
{
    public class User
    {
        public string Username { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string? ProfileImagePath { get; set; }
    }
}