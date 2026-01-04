using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class AreaFormAdminModel : PageModel
    {

        private readonly ICountryTblServices db;
        private readonly DbConnector dbConnector;
        private readonly IAreaTblServices adb;



        public AreaFormAdminModel(ICountryTblServices db, DbConnector dbConnector, IAreaTblServices adb)
        {
            this.db = db;
            this.dbConnector = dbConnector;
            this.adb = adb;
          
        }


        [BindProperty]
        public AreaTblDTO AreaTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }


        // start :-for Country fill in Area _______
        public CountryTblDTO CountryTblDTO { get; set; }

        // Below Line for fill category in the product
        public List<SelectListItem> DropCountryList { get; set; }


        // end :-for category fill in product _______
        public async Task<IActionResult> OnGet(int EditId)
        {
            // 1. Start :- For Country DropDown List __________
            var ResponseData = await dbConnector.GetData("select * from CountryTbl");
            if (ResponseData.ContainsKey("Data"))
            {
                DataTable dt = ResponseData["Data"] as DataTable;
                if (dt != null)
                {
                    DropCountryList = new List<SelectListItem>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropCountryList.Add(new SelectListItem
                        {
                            Value = dt.Rows[i]["CountryId"].ToString(),
                            Text = dt.Rows[i]["CountryName"].ToString()
                        });
                    }
                }
            }

           // return Page();
            // 1. End :- For Category DropDown List __________

            //start :-edit

            if (EditId > 0)
            {
                var responseData = await adb.GetByAreaId(EditId);

                if (responseData != null)
                {

                    if (responseData.ContainsKey("Model"))
                    {
                        AreaTblDTO = (AreaTblDTO)responseData["Model"];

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




        // Start :-Insert Area
        public async Task<IActionResult> OnPostCreateArea()
        {
            var ResponseData = await adb.AddArea(AreaTblDTO);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                return Page();
            }

        }
        // End :-Insert Product


        public async Task<IActionResult> OnPostUpdateArea()
        {
            var responseData = await adb.UpdateAreaTbl(AreaTblDTO.AreaId, AreaTblDTO);
            {
                if (!string.IsNullOrEmpty(responseData))
                {
                    Message = responseData;
                }
                return Page();
            }

            // End Update Third Category
        }
    }
}
