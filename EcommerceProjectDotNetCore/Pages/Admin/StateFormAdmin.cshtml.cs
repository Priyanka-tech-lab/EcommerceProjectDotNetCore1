using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class StateFormAdminModel : PageModel
    {
        private readonly ICountryTblServices db;
        private readonly IStateTblServices sdb;
        private readonly DbConnector dbConnector;

        public StateFormAdminModel(IStateTblServices sdb,DbConnector dbConnector, ICountryTblServices db)
        {
            this.db = db;
            this.sdb = sdb;
            this.dbConnector = dbConnector;
        }


        [BindProperty]
        public StateTblDTO StateTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }


        // start :-for Country fill in state _______
        [BindProperty]
        public CountryTblDTO CountryTblDTO { get; set; }


        // Below Line for fill category in the subate
        public List<SelectListItem> DropCountryList { get; set; }
        // End :- for Country fill in state ..


       


        public async Task<IActionResult> OnGet(int EditId)
        {
            //start :- category fill in sub category
            var ResponseData = await dbConnector.GetData("select * from CountryTbl");

            if (ResponseData.ContainsKey("Data"))
            {
                DataTable dt = ResponseData["Data"] as DataTable;

                if (dt != null)
                {
                    DropCountryList = new List<SelectListItem>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropCountryList.Add(new SelectListItem()
                        {
                            Text = dt.Rows[i]["CountryName"].ToString(),
                            Value = dt.Rows[i]["CountryId"].ToString(),

                        });
                    }
                }
            }
           
            //start :- category fill in sub category

            //start :-edit

            if (EditId > 0)
            {
                var responseData = await sdb.GetByStateId(EditId);

                if (responseData != null)
                {

                    if (responseData.ContainsKey("Model"))
                    {
                        StateTblDTO = (StateTblDTO)responseData["Model"];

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


        // start :- Insert  State ___________

        public async Task<IActionResult> OnPostCreateState()
        {
            var ResponseData = await sdb.AddState(StateTblDTO);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                return Page();
            }
        }

        // End Insert State ______________


        // start :- Update State ____________________

        public async Task<IActionResult> OnPostUpdateState()
        {
            var ResponseData = await sdb.UpdateState(StateTblDTO.StateId, StateTblDTO);



            if (!string.IsNullOrEmpty(ResponseData))
            {
                Message = ResponseData;

            }
            return Page();
        }

        // start :- Update State ____________________
    }
}
