using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class ThirdCategoryFormAdminModel : PageModel
    {
        [BindProperty]
        public ThirdCategoryTblDTO ThirdCategoryTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
