using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BirFikrimVar.Models
{
    public class Post
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public bool IsPublic { get; set; } = true;

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public int UserId { get; set; }

        public User? User { get; set; }

        public ICollection<Like> Likes { get; set; } = new List<Like>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
