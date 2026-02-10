using System;
using System.ComponentModel.DataAnnotations;

namespace LifeHacks.Models
{
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }

    public class ToDoItem : BaseActivity
    {
        [Required]
        public string TaskName { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public PriorityLevel Priority { get; set; }

        public DateTime? Deadline { get; set; }
    }
}
