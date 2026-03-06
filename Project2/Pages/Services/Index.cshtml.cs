using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Project2.Pages.Models;

namespace Project2.Pages.Services
{
    public class IndexModel : PageModel
    {
        public List<Service> Services { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Search { get; set; }

        public void OnGet()
        {
            Services = new List<Service>
            {
                new Service { Id = 1, Name = "Windows Optimization", Specialist = "System Engineer", Year = 2024, Description = "Optimization of Windows services", Price = 30 },

                new Service { Id = 2, Name = "Registry Optimization", Specialist = "Software Specialist", Year = 2024, Description = "Cleaning Windows registry", Price = 20 },

                new Service { Id = 3, Name = "Removing Bloatware", Specialist = "System Engineer", Year = 2024, Description = "Removing unnecessary programs", Price = 25 },

                new Service { Id = 4, Name = "Full System Optimization", Specialist = "Senior Engineer", Year = 2024, Description = "Full system performance optimization", Price = 50 }
            };

            if (!string.IsNullOrEmpty(Search))
            {
                Services = Services
                    .Where(s => s.Name.ToLower().Contains(Search.ToLower()))
                    .ToList();
            }
        }
    }
}