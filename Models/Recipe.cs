using System.ComponentModel.DataAnnotations;

namespace LifeHacks.Models
{
    public class Recipe : BaseActivity
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string Ingredients { get; set; } = string.Empty;

        public string Instructions { get; set; } = string.Empty;
    }
}
