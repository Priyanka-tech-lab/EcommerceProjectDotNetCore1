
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

        public async Task<IActionResult> OnGet(int EditId)
        {
            if (EditId > 0)
            {
                var responseData = await db.GetByBrandId(EditId);
                if (responseData != null)
                {
                    if (responseData.ContainsKey("Model"))
                    {
                        BrandTblDTO = (BrandTblDTO)responseData["Model"];
                    }
                    else if (responseData.ContainsKey("Error"))
                    {
                        Error = (string)responseData["Error"];
                    }

                }

            }
            return Page();
        }

        // 1.Start :- ________________________________________________ OnPostCreateBrand

        public async Task<IActionResult> OnPostCreateBrand()
        {

            if (BrandTblDTO.Icon == null)
            {
                ModelState.AddModelError("BrandTbl.Icon", "Please select an image");
            }
            else if(!ModelState.IsValid)
            {
                var ResponseData = await db.AddBrand(BrandTblDTO);
                {
                    if (!string.IsNullOrEmpty(ResponseData))
                    {
                        Message = ResponseData;
                    }
                  
                }
                return Page();
            }
            return Page();
        }

        // 1.End :- ________________________________________________ OnPostCreateBrand

        // Start :- Update Brand ____________________   

        public async Task<IActionResult> OnPostUpdateBrand()
        {
            if (!ModelState.IsValid)
            {
                return Page();

            }

            var responseData = await db.UpdateBrand(BrandTblDTO.BrandId, BrandTblDTO);

            {
                if (!string.IsNullOrEmpty(responseData))
                {
                    Message = responseData;
                }
                return Page();
            }


        }

        //End :- Update Brand ______________________
    }
}
