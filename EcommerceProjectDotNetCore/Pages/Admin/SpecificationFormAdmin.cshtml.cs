using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class SpecificationFormAdminModel : PageModel
    {
        [BindProperty]
        public SpecificationTypeTblDTO SpecificationTypeTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
