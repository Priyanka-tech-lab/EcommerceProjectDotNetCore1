using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class ProductFormAdminModel : PageModel
    {
        [BindProperty]
        public ProductTblDTO ProductTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
