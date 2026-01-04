
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.NTier;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CategoryFormAdminModel : PageModel
    {


        private readonly ICategoryTblServices db;




        public CategoryFormAdminModel(ICategoryTblServices db)
        {
            this.db = db;

        }

        [BindProperty]
        public CategoryTblDTO? CategoryTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }


        public async Task<IActionResult> OnGet(int EditId)
        {
            if (EditId > 0)
            {
                var responseData = await db.GetByCategoryId(EditId);
                if (responseData != null)
                {
                    if (responseData.ContainsKey("Model"))
                    {
                        CategoryTblDTO = (CategoryTblDTO)responseData["Model"];
                    }
                    else if (responseData.ContainsKey("Error"))
                    {
                        Error = (string)responseData["Error"];
                    }

                }

            }
            return Page();
        }


        // 1.Start :- ________________________________________________ OnPostCreateCate

        public async Task<IActionResult> OnPostCreateCategory()
        {
            if (CategoryTblDTO.Icon == null)
            {
                ModelState.AddModelError("CategoryTblDTO.Icon", "Please select an image");

            }
            else if (!ModelState.IsValid)
            {
                var ResponseData = await db.AddCategory(CategoryTblDTO);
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

        // 1.End :- ________________________________________________ OnPostCreateCate



        // start :- Update Category ____________________
        public async Task<IActionResult> OnPostUpdateCategory()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }


            var responseData = await db.UpdateCategory(CategoryTblDTO.CategoryId, CategoryTblDTO);

            {
                if (!string.IsNullOrEmpty(responseData))
                {
                    Message = responseData;
                }
                return Page();

                //


            }


        }
        // End :- Update Category ____________________

    }
}

