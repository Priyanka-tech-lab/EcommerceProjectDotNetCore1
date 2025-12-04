
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;


namespace EcommerceProjectDotNetCore.NTier
{

    public interface IProductTblServices
    {
        Task<string> AddProduct(ProductTblDTO Model);

        Task<string> UpdateProduct(int ProdId, ProductTblDTO Model);

        Task<string> DeleteProduct(int ProdId);
        Task<Dictionary<string, object>> GetByProductId(int ProdId);
        Task<Dictionary<string, object>> GetProductList();
    }
    public class ProductTblServices : IProductTblServices
    {
        private readonly DbConnector db;

        public ProductTblServices(DbConnector db)
        {
            this.db = db;

        }



        //1. Start Insert Product
        public async Task<string> AddProduct(ProductTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if subcategory already exist
                var Data = await db.GetData("Select * from ProductTbl Where Name = @ProdName", new SqlParameter[]
                {
                    new SqlParameter("@ProduName",Model.Name)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Product Id is Allready Exist.";
                        }
                    }
                }

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // for if category already exist
                var returnResponse = await db.InsertUpdateDelete("Insert into ProductTbl values(@Name,@Price,@CategoryId,@SubCategoryId,@ThirdCategory,@BrandId,@Photo,@Description,@Status,GETDATE())", new SqlParameter[] {


                 new SqlParameter("@Name",Model.Name),
                 new SqlParameter("@Price",Model.Price),
                 new SqlParameter("@CategoryId",Model.CategoryId),
                 new SqlParameter("@SubCategoryId",Model.SubCategoryId),
                 new SqlParameter("@ThirdCategoryId",Model.ThirdCategoryId),
                 new SqlParameter("@BrandId",Model.BrandId),
                 new SqlParameter("@Photo",Model.Icon),
                 new SqlParameter("@Description",Model.Description),
                 new SqlParameter("@Status",Model.Status),
      });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Product Successfully Inserted.";
                }
                else
                {
                    return returnResponse["Error"].ToString();
                }

            }
            catch (Exception Ex)
            {
                //throw;
                return Ex.ToString();

            }
        }

        // 2.Start Select Product _________________________________
        public async Task<Dictionary<string, object>> GetByProductId(int ProdId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from ProductTbl Where ProductId=@ProductId", new SqlParameter[] {
                    new SqlParameter("@ProductId",ProdId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            ProductTblDTO ProduTblDTO = new ProductTblDTO();

                            ProduTblDTO.Name = editDt.Rows[0]["Name"].ToString();
                            ProduTblDTO.Price = Convert.ToInt32(editDt.Rows[0]["Price"]);
                            ProduTblDTO.CategoryId = editDt.Rows[0]["CategoryId"].ToString();
                            ProduTblDTO.SubCategoryId = Convert.ToInt32(editDt.Rows[0]["SubCategoryId"]);
                            ProduTblDTO.ThirdCategoryId = editDt.Rows[0]["ThirdCategoryId"].ToString();
                            ProduTblDTO.IconPath = editDt.Rows[0]["Icon"].ToString();
                            ProduTblDTO.Description = editDt.Rows[0]["Description"].ToString();
                            ProduTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            ProduTblDTO.ProductId = Convert.ToInt32(editDt.Rows[0]["ProductId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model", ProduTblDTO}
                            };
                        }
                    }

                }
                else
                {
                    return new Dictionary<string, object>(){
                        {"Error",  returnResponse["Error"] }
                    };
                }
                return returnResponse;

            }
            catch (Exception Ex)
            {

                //throw;

                return new Dictionary<string, object>()
                {
                    {"Error",Ex.ToString() }
                };
            }
        }

        // 3.Start Select Product using List_________________________________
        public async Task<Dictionary<string, object>> GetProductList()
        {
            // throw new NotImplementedException();

            try
            {

                var returnResponse = await db.InsertUpdateDelete("select * From ProductTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<ProductTblDTO> ProdList = new List<ProductTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            ProdList.Add(new ProductTblDTO()
                            {
                                Name = row["Name"].ToString(),
                                Price = Convert.ToInt32(row["Price"]),
                                CategoryId = row["CategoryId"].ToString(),
                                SubCategoryId = Convert.ToInt32(row["SubCategoryId"]),
                                ThirdCategoryId = row["ThirdCategoryId"].ToString(),
                                BrandId = Convert.ToInt32(row["BrandId"]),
                                IconPath = row["Icon"].ToString(),
                                Description = row["Description"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                            return new Dictionary<string, object>()
                            {
                                {"ProdList",ProdList }
                            };
                        }
                    }

                }
                else
                {
                    return new Dictionary<string, object>(){
                        {"Error",  returnResponse["Error"] }
                    };
                }
                return returnResponse;



            }
            catch (Exception Ex)
            {

                //throw;

                return new Dictionary<string, object>() {
                    {"Error",Ex.ToString() }
                };

            }
        }

        // 4.Start Update Product _________________________________
        public async Task<string> UpdateProduct(int ProdId, ProductTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {

                if (ProdId == 0)
                {
                    return "ProductId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from PRoductTbl Where Name=@Name and ProductId=@ProductId", new SqlParameter[] {
                    new SqlParameter("@Name",Model.Name),
                    new SqlParameter("@ProductId",ProdId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Product Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                var returnResponse = await db.InsertUpdateDelete("Update ProductTbl Set Name=@Name,Price=Price,CategoryId=@CategoryId,SubCategoryId=@SubCategoryId,ThirdCategoryId=@ThirdCategoryId,BrandId=@BrandId,Photo=@Icon,Description=@Description,Status=@Status Where ThirdCategoryId=@ThirdCateId", new SqlParameter[] {

                    new SqlParameter("@NAme",Model.Name),
                    new SqlParameter("@Price",Model.Price),
                    new SqlParameter("@CategoryId",Model.CategoryId),
                    new SqlParameter("@SubCategoryId",Model.SubCategoryId),
                     new SqlParameter("@ThirdCategoryId",Model.ThirdCategoryId),
                     new SqlParameter("@BrandId",Model.BrandId),
                    new SqlParameter("@Photo",Model.Icon),
                     new SqlParameter("@Description",Model.Description),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@ProductId",ProdId)
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Product Successfully Updated.";

                }
                else
                {
                    return returnResponse["Error"].ToString();
                }

            }
            catch (Exception Ex)
            {

                //throw;

                return Ex.ToString();

            }
        }

        // 5.Start Delete Product _________________________________
        public async Task<string> DeleteProduct(int ProdId)
        {
            //throw new NotImplementedException();

            try
            {

                if (ProdId == 0)
                {
                    return "ProdId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from ProductTbl where ProductId=@Productid", new SqlParameter[]
                {
                    new SqlParameter("@Productid",ProdId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your ProductTbl Selected Data Successfully Delete.";
                }
                else
                {
                    return returnResponse["Error"].ToString();
                }
            }
            catch (Exception Ex)
            {

                //throw;

                return Ex.ToString();

            }
        }
    }
}
