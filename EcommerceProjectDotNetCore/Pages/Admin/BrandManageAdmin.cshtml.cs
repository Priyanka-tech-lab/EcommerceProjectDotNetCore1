using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class BrandManageAdminModel : PageModel
    {
        private readonly IBrandServices db;

        public BrandManageAdminModel(IBrandServices db)
        {
            this.db = db;
        }

        [BindProperty]
        public BrandTblDTO BrandTblDTO { get; set; }

        public List<BrandTblDTO> BrandList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await db.GetBrandList();

            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("BrandList"))
                {
                    BrandList = (List<BrandTblDTO>)ResponseData["BrandList"];
                }

            }
        }

        public async Task OnGet()
        {
            await FillGrid();

        }




        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await db.DeleteBrand(DeleteId);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                await FillGrid();
                return Page();
            }

        }
    }
}
