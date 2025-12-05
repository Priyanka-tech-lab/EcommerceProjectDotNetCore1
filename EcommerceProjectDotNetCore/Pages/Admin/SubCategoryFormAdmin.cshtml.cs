using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;


using System.Data;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.DAL;


namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class SubCategoryFormAdminModel : PageModel
    {

        private readonly ICategoryTblServices db;
        private readonly DbConnector dbConnector;

        public SubCategoryFormAdminModel(ICategoryTblServices db, DbConnector dbConnector)
        {
            this.db = db;
            this.dbConnector = dbConnector;

        }


        [BindProperty]
        public SubCategoryTblDTO SubCategoryTblDTO { get; set; }


        [BindProperty]
        public CategoryTblDTO CategoryTblDTO { get; set; }

          public  List<SelectListItem> DropCategoryList { get; set; }

        public async Task OnGet()
        {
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
                            Text = dt.Rows[i]["Category"].ToString(),
                            Value = dt.Rows[i]["CategoryId"].ToString(),

                        });
                    }
                }
            }

        }
    }
}
