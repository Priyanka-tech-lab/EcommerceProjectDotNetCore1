using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CountryFormAdminModel : PageModel
    {
        [BindProperty]
        public CountryTblDTO CountryTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
