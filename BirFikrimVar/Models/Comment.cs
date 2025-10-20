using System;
using System.ComponentModel.DataAnnotations;

namespace BirFikrimVar.Models
{
    public class Comment
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int PostId { get; set; }
        public int UserId { get; set; }

        public Post? Post { get; set; }
        public User? User { get; set; }
    }
}
