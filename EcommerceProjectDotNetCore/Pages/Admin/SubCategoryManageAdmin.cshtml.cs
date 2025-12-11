using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;
using System.Threading.Tasks;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class SubCategoryManageAdminModel : PageModel
    {
        private readonly ISubCategoryTblServices sdb;

        public SubCategoryManageAdminModel(ISubCategoryTblServices sdb)
        {
                this.sdb = sdb;
        }

        [BindProperty]
        public SubCategoryTblDTO SubCategoryTblDTO { get; set; }

        public List<SubCategoryTblDTO> SubCategoryList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }

        
        public async Task FillGrid()
        {
            var ResponseData = await sdb.GetSubCategoryList();
            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("SubCateList"))
                {
                    SubCategoryList = (List<SubCategoryTblDTO>)ResponseData["SubCateList"];
                }
            }
        }

        public async Task OnGet()
        {
            await FillGrid();
        }

        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await sdb.DeleteSubCategory(DeleteId);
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
