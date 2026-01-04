using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class ProductFormAdminModel : PageModel
    {
        private readonly ICategoryTblServices db;
        private readonly DbConnector dbConnector;
        private readonly IProductTblServices pdb;


        private readonly IBrandServices bdb;

        public ProductFormAdminModel(ICategoryTblServices db, DbConnector dbConnector, IProductTblServices pdb, IBrandServices bdb)
        {
            this.db = db;
            this.dbConnector = dbConnector;
            this.pdb = pdb;
            this.bdb = bdb;
        }

        [BindProperty]
        public ProductTblDTO ProductTblDTO { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }


        // start :-for category fill in product _______
        public CategoryTblDTO CategoryTblDTO { get; set; }

        // Below Line for fill category in the product
        public List<SelectListItem> DropCategoryList { get; set; }


        // end :-for category fill in product _______

        // start :- for brand fill in product-------
        public BrandTblDTO BrandTblDTO { get; set; }

        // Below line For fill Brand in  the product
        public List<SelectListItem> DropBrandList { get; set; }

        // End :- for brand fill in product-------


        // Start :- Fill Category Function Create ___________________________________________________________________________________
        public async Task<IActionResult> FillCategory()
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
                        DropCategoryList.Add(new SelectListItem
                        {
                            Value = dt.Rows[i]["CategoryId"].ToString(),
                            Text = dt.Rows[i]["Category"].ToString()
                        });
                    }
                }
            }
            return Page();
            // 1. End :- For Category DropDown List __________



        }


        // End :- Fill Category Function Create ___________________________________________________________________________________



        // Start :- Fill Brand Function Create ________________________________________________________________________________
        public async Task<IActionResult> FillBrand()
        {
            // 2. Start :- For Brand DropDown List
            var ResponseDataB = await dbConnector.GetData("select * from BrandTbl");
            if (ResponseDataB.ContainsKey("Data"))
            {
                DataTable dt = ResponseDataB["Data"] as DataTable;
                if (dt != null)
                {
                    DropBrandList = new List<SelectListItem>();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DropBrandList.Add(new SelectListItem
                        {
                            Value = dt.Rows[i]["BrandId"].ToString(),
                            Text = dt.Rows[i]["Brand"].ToString()
                        });
                    }
                }
            }
            return Page();

            // 2. End :- For Brand DropDown List
        }


        // End :- Fill Brand Function Create ___________________________________________________________________________________



        public async Task<IActionResult> OnGet(int EditId)
        {
            // Start :- Edit Product
            if (EditId > 0)
            {
                var responseData = await pdb.GetByProductId(EditId);
                if (responseData != null)
                {
                    if (responseData.ContainsKey("Model"))
                    {
                        ProductTblDTO = (ProductTblDTO)responseData["Model"];
                    }
                    else if (responseData.ContainsKey("Error"))
                    {
                        Error = (string)responseData["Error"];
                    }

                }

            }
            // End :- Edit Product


            await FillCategory();
            await FillBrand();
            return Page();

        }

        // Start :-Insert Product
        public async Task<IActionResult> OnPostCreateProduct()
        {
            if (ProductTblDTO.Icon == null)
            {
                ModelState.AddModelError("ProductTblDTO.Icon", "Please select an image");
                // fill category drop in the subcategory
                await FillCategory();
                await FillBrand();

            }
            else if (!ModelState.IsValid)
            {
                var ResponseData = await pdb.AddProduct(ProductTblDTO);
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
        // End :-Insert Product

        // Start :- Update Product

        public async Task<IActionResult> OnPostUpdateProduct()
        {
            if (ModelState.IsValid)
            {
                var responseData = await pdb.UpdateProduct(
                    ProductTblDTO.ProductId,
                    ProductTblDTO
                );

                if (!string.IsNullOrEmpty(responseData))
                {
                    Message = responseData;
                }
            }

            await FillCategory();
            await FillBrand();
            return Page();
        }

        // End :- Update Product
    }
}