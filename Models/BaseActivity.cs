using System;
using System.ComponentModel.DataAnnotations;

namespace LifeHacks.Models
{
    public abstract class BaseActivity
    {
        [Key]
        public int Id { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string UserId { get; set; } = string.Empty;
    }
}
