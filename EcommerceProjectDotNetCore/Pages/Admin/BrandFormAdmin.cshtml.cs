
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class BrandFormAdminModel : PageModel
    {
        private readonly IBrandServices db;

        public BrandFormAdminModel(IBrandServices db)
        {
            this.db = db;
        }

        [BindProperty]
        public BrandTblDTO?  BrandTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        public void OnGet()
        {
        }

        // 1.Start :- ________________________________________________ OnPostCreateBrand

        public async Task<IActionResult> OnPostCreateBrand()
        {
            var ResponseData = await db.AddBrand(BrandTblDTO);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                return Page();
            }
        }

        // 1.End :- ________________________________________________ OnPostCreateBrand
    }
}
