
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EcommerceProjectDotNetCore.NTier

{

    public interface ICategoryTblServices
    {
        Task<string> AddCategory(CategoryTblDTO Model);

        Task<string> UpdateCategory(int CateId, CategoryTblDTO Model);

        Task<string> DeleteCategory(int CateId);
        Task<Dictionary<string, object>> GetByCategoryId(int CateId);
       Task<Dictionary<string, object>> GetCategoryList();
    }

    public class CategoryTblServices : ICategoryTblServices
    {
        private readonly DbConnector db;
        private readonly IWebHostEnvironment webHostEnvironment;

        public CategoryTblServices(DbConnector db, IWebHostEnvironment webHostEnvironment)
        {
            this.db = db;
            this.webHostEnvironment = webHostEnvironment;
        }


        //1. Start Insert Category_________________________________
        public async Task<string> AddCategory(CategoryTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if category already exist
                var Data = await db.GetData("Select * from CategoryTbl Where Category = @Category", new SqlParameter[]
                {
                    new SqlParameter("@Category",Model.Category)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Category Id is Allready Exist.";
                        }
                    }
                }             

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // For Image Upload
                if (Model.Icon != null)
                {

                    if (Model.Icon.Length > 0)
                    {
                        string ImageName = System.DateTime.Now.ToString("ddMMyyymmhhfffff");
                        string Extension = Path.GetExtension(Model.Icon.FileName);
                        string NewName = ImageName + Extension;

                        FileStream fs = new FileStream(Path.Combine(webHostEnvironment.WebRootPath, "img", NewName), FileMode.Create);
                        Model.Icon.CopyTo(fs);
                        fs.Close();
                        fs.Dispose();

                        Model.IconPath = "/img/" + NewName;


                    }

                }


                // for if category already exist
                var returnResponse = await db.InsertUpdateDelete("Insert into CategoryTbl values(@Category,@Icon,@Status,GETDATE())", new SqlParameter[] {
                    new SqlParameter("@Category",Model.Category),
                    new SqlParameter("@Icon",Model.IconPath),
                    new SqlParameter("@Status",Model.Status),
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Category Successfully Inserted.";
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
        // 1.End Insert Category_________________________________


        // 2.Start Select Category_________________________________
        public async Task<Dictionary<string, object>> GetByCategoryId(int CateId)
        {
            //throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from CategoryTbl Where CategoryId=@CategoryId", new SqlParameter[] {
                    new SqlParameter("@CategoryId",CateId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            CategoryTblDTO CateTblDTO = new CategoryTblDTO();

                            CateTblDTO.Category = editDt.Rows[0]["Category"].ToString();
                            CateTblDTO.IconPath = editDt.Rows[0]["Icon"].ToString();
                            CateTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            CateTblDTO.CategoryId = Convert.ToInt32(editDt.Rows[0]["CategoryId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",CateTblDTO}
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
        // 2.End Select Category_________________________________


        // 3.Start Select Category using List_________________________________
        public async Task<Dictionary<string, object>> GetCategoryList()
        {
            // throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From CategoryTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<CategoryTblDTO> CateList = new List<CategoryTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            CateList.Add(new CategoryTblDTO()
                            {
                                CategoryId = Convert.ToInt32(row["CategoryId"]),
                                Category = row["Category"].ToString(),
                                IconPath = row["Icon"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])
                                
                            });

                          
                        }

                        return new Dictionary<string, object>()
                            {
                                {"CateList",CateList }
                            };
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
        // 3.End Select Category using List_________________________________

        // 4.Start Update Category_________________________________
        public async Task<string> UpdateCategory(int CateId, CategoryTblDTO Model)
        {
            try
            {
                if (CateId == 0)
                    return "CategoryId is Zero";

                if (Model == null)
                    return "Model is null";


                var Data = await db.GetData("Select * from CategoryTbl Where Category=@Cate and CategoryId!=@CateId", new SqlParameter[] {
                    new SqlParameter("@Cate",Model.Category),
                    new SqlParameter("@CateId",CateId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Category Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // Upload new image only if selected
                if (Model.Icon != null && Model.Icon.Length > 0)
                {
                    string ImgName = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                    string Ext = Path.GetExtension(Model.Icon.FileName);
                    string NewName = ImgName + Ext;

                    FileStream fs = new FileStream(Path.Combine(webHostEnvironment.WebRootPath, "img", NewName), FileMode.Create);
                    Model.Icon.CopyTo(fs);
                    fs.Close();
                    Model.IconPath = "/img/" + NewName;
                }

                // Update query (IconPath must be passed, not Icon)
                var returnResponse = await db.InsertUpdateDelete(
                    "Update CategoryTbl Set Category=@Category, Icon=@Icon, Status=@Status Where CategoryID=@CateId",
                    new SqlParameter[]
                    {
                new SqlParameter("@Category", Model.Category),
                new SqlParameter("@Icon", Model.IconPath), // fix here
                new SqlParameter("@Status", Model.Status),
                new SqlParameter("@CateId", CateId)
                    });

                if (returnResponse.ContainsKey("Status"))
                    return "Category Successfully Updated.";
                else
                    return returnResponse["Error"].ToString();
            }
            catch (Exception Ex)
            {
                return Ex.ToString();
            }
        }

        // 4.End Update Category_________________________________


        // 5.Start Delete Category_________________________________
        public async Task<string> DeleteCategory(int CateId)
        {
            // throw new NotImplementedException();

            try
            {

                if (CateId == 0)
                {
                    return "CateId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from CategoryTbl where CategoryId=@Categoryid", new SqlParameter[]
                {
                    new SqlParameter("@Categoryid",CateId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your CategoryTbl Selected Data Successfully Delete.";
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
        // 5.End Delete Category_________________________________





    }
}
