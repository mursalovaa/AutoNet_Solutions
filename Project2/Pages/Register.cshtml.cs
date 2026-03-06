using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Project2.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        [Required]
        public string Name { get; set; } = "";

        [BindProperty]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required]
        public DateTime Date { get; set; }

        [BindProperty]
        [Required]
        public string ServiceType { get; set; } = "";

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            return RedirectToPage("Confirmation");
        }
    }
}