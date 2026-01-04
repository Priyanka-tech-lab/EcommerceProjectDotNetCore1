using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class ThirdCategoryFormAdminModel : PageModel
    {
        private readonly ICategoryTblServices db;
        private readonly DbConnector dbConnector;
        private readonly IThirdCategoryTblServices tdb;

        public ThirdCategoryFormAdminModel(ICategoryTblServices db, DbConnector dbConnector, IThirdCategoryTblServices tdb)
        {

            this.db = db;
            this.dbConnector = dbConnector;
            this.tdb = tdb;
        }

        [BindProperty]
        public ThirdCategoryTblDTO ThirdCategoryTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        // start :-for category fill in third category _______

        [BindProperty]
        public CategoryTblDTO CategoryTblDTO { get; set; }

        // Below Line for fill category in the subate
        public List<SelectListItem> DropCategoryList { get; set; }
        // end :-for category fill in third category _______


        private async Task FillCategoryDrop()
        {
            // 1. Start :- For Category DropDown List __________
            var ResponseData = await dbConnector.GetData("select * from CategoryTbl");

            if (ResponseData.ContainsKey("Data"))
            {
                DataTable dt = ResponseData["Data"] as DataTable;

                if (dt != null)
                {
                    DropCategoryList = new List<SelectListItem>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropCategoryList.Add(new SelectListItem()
                        {
                            Value = dt.Rows[i]["CategoryId"].ToString(),
                            Text = dt.Rows[i]["Category"].ToString(),
                        });
                    }
                }
            }


            // 1. End :- For Category DropDown List __________
        }


        public async Task<IActionResult> OnGet(int EditId)
        {


            // fill category drop in the subcategory
            await FillCategoryDrop();




            //start :-edit

            if (EditId > 0)
            {
                var responseData = await tdb.GetByThirdCategoryId(EditId);

                if (responseData != null)
                {

                    if (responseData.ContainsKey("Model"))
                    {
                        ThirdCategoryTblDTO = (ThirdCategoryTblDTO)responseData["Model"];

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


        // Start :-Insert Third Category
        public async Task<IActionResult> OnPostCreateThirdCategory()
        {
            if (ThirdCategoryTblDTO.Icon == null)
            {
                ModelState.AddModelError("ThirdCategoryTblDTO.Icon", "Please select an image");
                // fill category drop in the subcategory
                 await FillCategoryDrop();

            }
            else if (!ModelState.IsValid)
            {
                var ResponseData = await tdb.AddThirdCategory(ThirdCategoryTblDTO);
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
        // End :-Insert Third Category

        // Start :- Update Third Category

        public async Task<IActionResult> OnPostUpdateThirdCategory()
        {
            if (!ModelState.IsValid)
            {
                // return Page();

                var responseData = await tdb.UpdateThirdCategory(ThirdCategoryTblDTO.ThirdCategoryId, ThirdCategoryTblDTO);
                {
                    if (!string.IsNullOrEmpty(responseData))
                    {
                        Message = responseData;
                    }
                    return Page();
                }
            }
            return Page();
           

            // End Update Third Category
        }
    }
}