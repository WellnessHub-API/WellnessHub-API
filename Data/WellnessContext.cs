using Microsoft.EntityFrameworkCore;
using WellnessHubAPI.Models;

namespace WellnessHubAPI.Data
{
    public class WellnessContext : DbContext
    {
        public WellnessContext(DbContextOptions<WellnessContext> options) : base(options) { }

        public DbSet<MoodEntry> MoodEntries { get; set; } 
    }
}