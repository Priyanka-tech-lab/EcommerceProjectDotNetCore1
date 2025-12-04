using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CityFormAdminModel : PageModel
    {
        [BindProperty]
        public CityTblDTO CityTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
