using System.Collections.Generic;

namespace LifeHacks.Models.ViewModels
{
    public class DashboardViewModel
    {
        public decimal TotalMoneySpent { get; set; }
        public int PendingTasksCount { get; set; }
        public HealthLog? TodayHealth { get; set; }

        public List<FinanceEntry> RecentFinance { get; set; } = new List<FinanceEntry>();
        public List<FoodPrep> RecentFoodPrep { get; set; } = new List<FoodPrep>();
        public List<ToDoItem> RecentToDo { get; set; } = new List<ToDoItem>();
        public List<HealthLog> RecentHealth { get; set; } = new List<HealthLog>();
    }
}
