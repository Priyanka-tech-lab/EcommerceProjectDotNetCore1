using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using System.Data;



namespace EcommerceProjectDotNetCore.NTier
{

    public interface IThirdCategoryTblServices
    {
        Task<string> AddThirdCategory(ThirdCategoryTblDTO Model);

        Task<string> UpdateThirdCategory(int ThirdCateId, ThirdCategoryTblDTO Model);

        Task<string> DeleteThirdCategory(int ThirdCateId);
        Task<Dictionary<string, object>> GetByThirdCategoryId(int ThirdCateId);
        Task<Dictionary<string, object>> GetThirdCategoryList();
    }

    public class ThirdCategoryTblServices : IThirdCategoryTblServices
    {

        private readonly DbConnector db;
        private readonly IWebHostEnvironment webHostEnvironment;

        public ThirdCategoryTblServices(DbConnector db, IWebHostEnvironment webHostEnvironment)
        {
            this.db = db;
            this.webHostEnvironment = webHostEnvironment;
           
        }

        //1. Start Insert SubCategory_________________________________
        public async Task<string> AddThirdCategory(ThirdCategoryTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if subcategory already exist
                var Data = await db.GetData("Select * from ThirdCategoryTbl Where ThirdCategory = @ThirdCategory", new SqlParameter[]
                {
                    new SqlParameter("@ThirdCategory",Model.ThirdCategory)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This ThirdCategory Id is Allready Exist.";
                        }
                    }
                }

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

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
                var returnResponse = await db.InsertUpdateDelete("Insert into ThirdCategoryTbl(CategoryId,SubCategoryId, ThirdCategory, Icon, Status, EntryDate) values(@CategoryId,@SubCategoryId,@ThirdCategory,@Icon,@Status,GETDATE())", new SqlParameter[] {
                 new SqlParameter("@CategoryId",Model.CategoryId),
                 new SqlParameter("@SubCategoryId",Model.SubCategoryId),
                 new SqlParameter("@ThirdCategory",Model.ThirdCategory),
                 new SqlParameter("@Icon",Model.IconPath),
                 new SqlParameter("@Status",Model.Status),
      });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your ThirdCategory Successfully Inserted.";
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

        // 2.Start Select SubCategory_________________________________
        public async Task<Dictionary<string, object>> GetByThirdCategoryId(int ThirdCateId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from ThirdCategoryTbl Where ThirdCategoryId=@ThirdCategoryId", new SqlParameter[] {
                    new SqlParameter("@ThirdCategoryId",ThirdCateId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            ThirdCategoryTblDTO ThirdCateTblDTO = new ThirdCategoryTblDTO();

                            ThirdCateTblDTO.CategoryId = Convert.ToInt32(editDt.Rows[0]["CategoryId"]);
                            ThirdCateTblDTO.SubCategoryId = Convert.ToInt32(editDt.Rows[0]["SubCategoryId"]);
                            ThirdCateTblDTO.ThirdCategory = editDt.Rows[0]["ThirdCategory"].ToString();
                            ThirdCateTblDTO.IconPath = editDt.Rows[0]["Icon"].ToString();
                            ThirdCateTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            ThirdCateTblDTO.ThirdCategoryId = Convert.ToInt32(editDt.Rows[0]["ThirdCategoryId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",ThirdCateTblDTO}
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


        // 3.Start Select SubCategory using List_________________________________
        public async Task<Dictionary<string, object>> GetThirdCategoryList()
        {
            //throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From ThirdCategoryTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<ThirdCategoryTblDTO> ThirdCateList = new List<ThirdCategoryTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            ThirdCateList.Add(new ThirdCategoryTblDTO()
                            {
                                ThirdCategoryId = Convert.ToInt32(row["ThirdCategoryId"]),
                                CategoryId = Convert.ToInt32(row["CategoryId"]),
                                SubCategoryId = Convert.ToInt32(row["SubCategoryId"]),
                                ThirdCategory = row["ThirdCategory"].ToString(),
                                IconPath = row["Icon"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                          
                        }
                        return new Dictionary<string, object>()
                            {
                                {"ThirdCateList",ThirdCateList }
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

        // 4.Start Update SubCategory_________________________________
        public async Task<string> UpdateThirdCategory(int ThirdCateId, ThirdCategoryTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {

                if (ThirdCateId == 0)
                {
                    return "ThirdCategoryId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from ThirdCategoryTbl Where ThirdCategory=@ThirdCate and ThirdCategoryId!=@ThirdCateId", new SqlParameter[] {
                    new SqlParameter("@ThirdCate",Model.ThirdCategory),
                    new SqlParameter("@ThirdCateId",ThirdCateId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This ThirdCategory Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }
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
                var returnResponse = await db.InsertUpdateDelete("Update ThirdCategoryTbl Set CategoryId=@CategoryId,SubCategoryId=@SubCategoryId,ThirdCategory=@ThirdCategory,Icon=@Icon,Status=@Status Where ThirdCategoryId=@ThirdCateId", new SqlParameter[] {
                    new SqlParameter("@CategoryId",Model.CategoryId),
                    new SqlParameter("@SubCategoryId",Model.SubCategoryId),
                     new SqlParameter("@ThirdCategory", Model.ThirdCategory),
                    new SqlParameter("@Icon",Model.IconPath),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@ThirdCateId",ThirdCateId)
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Registration Successfully Updated.";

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

        // 5.Start Delete SubCategory_________________________________
        public async Task<string> DeleteThirdCategory(int ThirdCateId)
        {
            // throw new NotImplementedException();

            try
            {

                if (ThirdCateId == 0)
                {
                    return "ThirdCateId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from ThirdCategoryTbl where ThirdCategoryId=@ThirdCateid", new SqlParameter[]
                {
                    new SqlParameter("@ThirdCateid",ThirdCateId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your ThirdCategoryTbl Selected Data Successfully Delete.";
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
