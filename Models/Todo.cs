using System;

namespace Backend.Models
{
    public class Todo
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
        
        // Bonus: Hashing for integrity
        public string? PreviousHash { get; set; }
        public string? Hash { get; set; }
    }
}
