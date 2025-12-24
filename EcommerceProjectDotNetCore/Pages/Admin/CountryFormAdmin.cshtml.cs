using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.NTier;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CountryFormAdminModel : PageModel
    {
        private readonly ICountryTblServices db;

        public CountryFormAdminModel(ICountryTblServices db)
        {
            this.db = db;
        }

        [BindProperty]
        public CountryTblDTO CountryTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }


        public async Task<IActionResult> OnGet(int EditId)
        {
            if (EditId > 0)
            {
                var responseData = await db.GetByCountryId(EditId);
                if (responseData != null)
                {
                    if (responseData.ContainsKey("Model"))
                    {
                        CountryTblDTO = (CountryTblDTO)responseData["Model"];
                    }
                    else if (responseData.ContainsKey("Error"))
                    {
                        Error = (string)responseData["Error"];
                    }

                }

            }
            return Page();
        }



        // 1. start :- data insert

        public async Task<IActionResult> OnPostCreateCountry()
        {
            var ResponseData = await db.AddCountry(CountryTblDTO);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                return Page();
            }
        }

        // 1. end :- data insert 



        // start :- Update Category ____________________
        public async Task<IActionResult> OnPostUpdateCountry()
        {
            var responseData = await db.UpdateCountry(CountryTblDTO.CountryId, CountryTblDTO);

            {
                if (!string.IsNullOrEmpty(responseData))
                {
                    Message = responseData;
                }
                return Page();
            }


        }
        // End :- Update Category ____________________
    }
}
