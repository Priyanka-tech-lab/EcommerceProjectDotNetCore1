using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CountryManageAdminModel : PageModel
    {
        private readonly ICountryTblServices db;

        public CountryManageAdminModel(ICountryTblServices db)
        {
            this.db = db;
        }
        [BindProperty]
        public CountryTblDTO CountryTblDTO { get; set; }

        public List<CountryTblDTO> CountryList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await db.GetCountryList();

            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("CountryList"))
                {
                    CountryList = (List<CountryTblDTO>)ResponseData["CountryList"];
                }

            }
        }





        public async Task OnGet()
        {
            await FillGrid();

        }



        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await db.DeleteCountry(DeleteId);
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
