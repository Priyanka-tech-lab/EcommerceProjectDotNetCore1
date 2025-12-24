using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class CityFormAdminModel : PageModel
    {

        private readonly ICountryTblServices db;
        private readonly DbConnector dbConnector;
        private readonly ICityTblServices sdb;

        public CityFormAdminModel(ICountryTblServices db,DbConnector dbConnector,ICityTblServices sdb)
        {
            this.db = db;
            this.dbConnector = dbConnector;
            this.sdb = sdb;
            
        }

        [BindProperty]
        public CityTblDTO CityTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        // start :-for country fill in citydrop _______

        [BindProperty]
        public CategoryTblDTO CountryTblDTO { get; set; }

        // Below Line for fill country in the city
        public List<SelectListItem> DropCountryList { get; set; }
        // end :-for country fill in citydrop _______


        public async Task<IActionResult> OnGet()
        {
            // 1. Start :- For Category DropDown List __________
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
                            Value = dt.Rows[i]["CountryId"].ToString(),
                            Text = dt.Rows[i]["CountryName"].ToString(),
                        });
                    }
                }
            }
            return Page();

            // 1. End :- For Category DropDown List __________

        }


        // Start :-Insert Third Category
        public async Task<IActionResult> OnPostCreateCity()
        {
            var ResponseData = await sdb.AddCity(CityTblDTO);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                return Page();
            }


        }
        // End :-Insert Third Category
    }
}
