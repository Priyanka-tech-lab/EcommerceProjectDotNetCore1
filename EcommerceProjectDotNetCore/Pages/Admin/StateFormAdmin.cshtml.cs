using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class StateFormAdminModel : PageModel
    {
        [BindProperty]
        public StateTblDTO StateTblDTO { get; set; }
        public void OnGet()
        {
        }
    }
}
