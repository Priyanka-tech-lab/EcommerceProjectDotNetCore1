using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class ProductManageAdminModel : PageModel
    {

        private readonly IProductTblServices db;

        public ProductManageAdminModel(IProductTblServices db)
        {
            this.db = db;
        }

        [BindProperty]
        public ProductTblDTO ProductTblDTO { get; set; }

        public List<ProductTblDTO> ProductList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await db.GetProductList();

            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("ProductList"))
                {
                    ProductList = (List<ProductTblDTO>)ResponseData["ProductList"];
                }

            }
        }

        public async Task OnGet()
        {
            await FillGrid();
        }

        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await db.DeleteProduct(DeleteId);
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
