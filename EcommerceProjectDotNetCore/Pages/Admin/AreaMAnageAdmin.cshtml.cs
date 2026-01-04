using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class AreaMAnageAdminModel : PageModel
    {
        private readonly IAreaTblServices db;

       

        public AreaMAnageAdminModel(IAreaTblServices db)
        {
            this.db = db;
        }

        [BindProperty]
        public AreaTblDTO AreaTblDTO { get; set; }

        public List<AreaTblDTO> AreaList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await db.GetAreaList();

            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("AreaList"))
                {
                    AreaList = (List<AreaTblDTO>)ResponseData["AreaList"];
                }

            }
        }

        public async Task OnGet()
        {
            await FillGrid();
        }

        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await db.DeleteArea(DeleteId);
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
