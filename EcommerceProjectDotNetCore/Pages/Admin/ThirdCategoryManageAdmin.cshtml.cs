using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.IdentityModel.Tokens;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class ThirdCategoryManageAdminModel : PageModel
    {
        private readonly IThirdCategoryTblServices tdb;

        public ThirdCategoryManageAdminModel(IThirdCategoryTblServices tdb)
        {
            this.tdb = tdb;
                
        }

        [BindProperty]
        public ThirdCategoryTblDTO ThirdCategoryTblDTO { get; set; }

        public List<ThirdCategoryTblDTO> ThirdCategoryList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await tdb.GetThirdCategoryList();
            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("ThirdCateList"))
                {
                    ThirdCategoryList = (List<ThirdCategoryTblDTO>)ResponseData["ThirdCateList"];
                  
                }
            }
        }
        public async Task OnGet()
        {

           await  FillGrid();
        }

        public async Task<IActionResult> OnPostDelete(int DeleteId) 
        {
            var ResponseData =  await tdb.DeleteThirdCategory(DeleteId);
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
