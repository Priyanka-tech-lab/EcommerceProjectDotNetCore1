using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;
namespace EcommerceProjectDotNetCore.Pages.Admin
{


    public class CategoryManageAdminModel : PageModel
    {

        private readonly ICategoryTblServices db;

        public CategoryManageAdminModel(ICategoryTblServices db)
        {
            this.db = db;
        }

        [BindProperty]
        public CategoryTblDTO CategoryTblDTO { get; set; }

        public List<CategoryTblDTO> CategoryList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await db.GetCategoryList();

            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("CateList"))
                {
                    CategoryList = (List<CategoryTblDTO>)ResponseData["CateList"];
                }

            }
        }

     
       


        public async Task OnGet()
        {
            await FillGrid();
         
        }



        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await db.DeleteCategory(DeleteId);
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
