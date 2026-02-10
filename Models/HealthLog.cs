using System.ComponentModel.DataAnnotations;

namespace LifeHacks.Models
{
    public class HealthLog : BaseActivity
    {
        public double Weight { get; set; }

        public double WaterIntake { get; set; }

        public double SleepHours { get; set; }

        public string Mood { get; set; } = string.Empty;
    }
}
