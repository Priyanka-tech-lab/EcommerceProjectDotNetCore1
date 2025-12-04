using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class BrandFormAdminModel : PageModel
    {
        [BindProperty]
        public BrandTblDTO BrandTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
