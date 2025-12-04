using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class SpecificationOptionFormAdminModel : PageModel
    {
        [BindProperty]
        public SpecificationOptionTblDTO SpecificationOptionTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
