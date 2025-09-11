using System.ComponentModel.DataAnnotations;

namespace WellnessHubAPI.Models
{
    public class Habit
    {
        public int Id { get; set; }
        public string User { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}