using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CityMAnageAdminModel : PageModel
    {
        private readonly ICityTblServices cdb;


        public CityMAnageAdminModel(ICityTblServices cdb)
        {
            this.cdb = cdb;  
        }

        [BindProperty]
        public CityTblDTO CityTblDTO { get; set; }

        public List<CityTblDTO> CityList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await cdb.GetCityList();
            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("CityList"))
                {
                    CityList = (List<CityTblDTO>)ResponseData["CityList"];

                }
            }
        }
        public async Task OnGet()
        {

            await FillGrid();
        }

        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await cdb.DeleteCity(DeleteId);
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
