

using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using static System.Net.Mime.MediaTypeNames;


namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class SubCategoryFormAdminModel : PageModel
    {

        private readonly ICategoryTblServices db;
        private readonly DbConnector dbConnector;

        private readonly ISubCategoryTblServices sdb;

        public SubCategoryFormAdminModel(ICategoryTblServices db, DbConnector dbConnector, ISubCategoryTblServices sdb)
        {
            this.db = db;
            this.dbConnector = dbConnector;
            this.sdb = sdb;

        }



        [BindProperty]
        public SubCategoryTblDTO SubCategoryTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        // start :-for category fill in sub category _______
        [BindProperty]
        public CategoryTblDTO CategoryTblDTO { get; set; }


        // Below Line for fill category in the subate
        public List<SelectListItem> DropCategoryList { get; set; }
        // End :- for category fill in sub category ..

        // start :- fill category drop in the subcategory
        private async Task  FillCategoryDrop()
        {
            //start :- category fill in sub category
            var ResponseData = await dbConnector.GetData("select * from CategoryTbl");

            if (ResponseData.ContainsKey("Data"))
            {
                DataTable dt = ResponseData["Data"] as DataTable;

                if (dt != null)
                {
                    DropCategoryList = new List<SelectListItem>();
                    for (int i = 0; i<dt.Rows.Count; i++)
                    {
                        DropCategoryList.Add(new SelectListItem()
        {
            Text = dt.Rows[i]["Category"].ToString(),
                            Value = dt.Rows[i]["CategoryId"].ToString(),

                        });
                    }
}
            }
            //start :- category fill in sub category
        }
        // end :- fill category drop in the subcategory

        // 1. For Category DropDown List __________
        public async Task<IActionResult> OnGet(int EditId)
        {
            // fill category drop in the subcategory
              await FillCategoryDrop();


            //start :-edit

            if (EditId > 0)
            {
                var responseData = await sdb.GetBySubCategoryId(EditId);

                if (responseData != null)
                {

                    if (responseData.ContainsKey("Model"))
                    {
                        SubCategoryTblDTO = (SubCategoryTblDTO)responseData["Model"];

                    }
                    else if (responseData.ContainsKey("Error"))
                    {
                        Error = (string)responseData["Error"];
                    }


                }

            }

            return Page();
            //end :-edit

        }

        // End. For Category DropDown List __________



        // start :- Insert Sub Category ___________

        public async Task<IActionResult> OnPostCreateSubCategory()
        {
            if (SubCategoryTblDTO.Icon == null)
            {
                ModelState.AddModelError("SubCategoryTblDTO.Icon", "Please select an image");
                await FillCategoryDrop();

            }

            else if (!ModelState.IsValid)
            {
                var ResponseData = await sdb.AddSubCategory(SubCategoryTblDTO);
                {
                    if (!string.IsNullOrEmpty(ResponseData))
                    {
                        Message = ResponseData;
                    }
                    return Page();
                }

            }
            return Page();
          
           

            //


        }

        // End Insert Sub Category ______________


        // start :- Update SubCategory ____________________

        public async Task<IActionResult> OnPostUpdateSubCategory()
        {

            if (!ModelState.IsValid)
            {

                // return Page();
                var ResponseData = await sdb.UpdateSubCategory(SubCategoryTblDTO.SubCategoryId, SubCategoryTblDTO);
                {
                    if (!string.IsNullOrEmpty(ResponseData))
                    {
                        Message = ResponseData;

                    }
                    return Page();
                }


            }
            return Page();




        }

        // start :- Update SubCategory ____________________











    }

}
