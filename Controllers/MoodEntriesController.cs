using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WellnessHubAPI.Data;
using WellnessHubAPI.Models;

namespace WellnessHubAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoodEntriesController : ControllerBase
    {
        private readonly WellnessContext _context;

        public MoodEntriesController(WellnessContext context)
        {
            _context = context;
        }
        
    }
}