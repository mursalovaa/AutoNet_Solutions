using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Project2.Pages.Models;
using System.Collections.Generic;
using System.Linq;

namespace Project2.Pages.Services
{
    public class DetailsModel : PageModel
    {
        public Service Service { get; set; }

        public void OnGet(int id)
        {
            var services = new List<Service>
            {
                new Service
                {
                    Id = 1,
                    Name = "Windows Optimization",
                    Specialist = "System Engineer",
                    Year = 2024,
                    Description = "Optimization of Windows services",
                    Price = 30
                },

                new Service
                {
                    Id = 2,
                    Name = "Registry Optimization",
                    Specialist = "Software Specialist",
                    Year = 2024,
                    Description = "Cleaning Windows registry",
                    Price = 20
                }
            };

            Service = services.FirstOrDefault(s => s.Id == id);
        }
    }
}