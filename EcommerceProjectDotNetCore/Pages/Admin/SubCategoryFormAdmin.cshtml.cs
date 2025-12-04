using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class SubCategoryFormAdminModel : PageModel
    {
        [BindProperty]
        public SubCategoryTblDTO SubCategoryTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
