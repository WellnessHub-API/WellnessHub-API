using System.ComponentModel.DataAnnotations;


namespace WellnessHubAPI.Models
{
    public class MoodEntry
    {
        public int Id { get; set; }
        public string User { get; set; } = string.Empty;
        public DateTime EntryDate { get; set; }
        public string Mood { get; set; } = string.Empty;
        public int Energy { get; set; }
        public double SleepHours { get; set; }
        public int StressLevel { get; set; }
    }
}