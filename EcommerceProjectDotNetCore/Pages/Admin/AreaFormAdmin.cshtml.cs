using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class AreaFormAdminModel : PageModel
    {
        [BindProperty]
        public AreaTblDTO AreaTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
