
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.SqlClient;
using System.Data;



namespace EcommerceProjectDotNetCore.NTier
{
    public interface ISubCategoryTblServices
    {
        Task<string> AddSubCategory(SubCategoryTblDTO Model);

        Task<string> UpdateSubCategory(int SubCateId, SubCategoryTblDTO Model);

        Task<string> DeleteSubCategory(int SubCateId);
        Task<Dictionary<string, object>> GetBySubCategoryId(int SubCateId);
        Task<Dictionary<string, object>> GetSubCategoryList();
    }

    public class SubCategoryTblServices : ISubCategoryTblServices
    {
        private readonly DbConnector db;
        private readonly IWebHostEnvironment webHostEnvironment;
       // private readonly ISubCategoryTblServices sdb;

        public SubCategoryTblServices(DbConnector db,IWebHostEnvironment webHostEnvironment)
        {
            this.db = db;
            this.webHostEnvironment = webHostEnvironment;
           // this.sdb = sdb;


        }
        //1. Start Insert SubCategory_________________________________
        public async Task<string> AddSubCategory(SubCategoryTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if subcategory already exist
                var Data = await db.GetData("Select * from SubCategoryTbl Where SubCategory = @SubCategory", new SqlParameter[]
                {
                    new SqlParameter("@SubCategory",Model.SubCategory)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This SubCategory Id is Allready Exist.";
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
                var returnResponse = await db.InsertUpdateDelete("Insert into SubCategoryTbl(SubCategory, CategoryId, Icon, Status, EntryDate) values(@SubCategory,@CategoryId,@Icon,@Status,GETDATE())", new SqlParameter[] {
               
                 new SqlParameter("@SubCategory",Model.SubCategory),
                 new SqlParameter("@CategoryId",Model.CategoryId),
                 new SqlParameter("@Icon",Model.IconPath),
                 new SqlParameter("@Status",Model.Status),
      });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your SubCategory Successfully Inserted.";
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
        //1. End Insert SubCategory_________________________________
       
        // 2.Start Select SubCategory_________________________________
        public async Task<Dictionary<string, object>> GetBySubCategoryId(int SubCateId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnresponse = await db.GetData("select * from SubCategoryTbl where SubCategoryId=@SubCategoryId", new SqlParameter[] {
                    new SqlParameter("@SubCategoryId",SubCateId)
                });
                if (returnresponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnresponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            SubCategoryTblDTO SubCateTblDTO = new SubCategoryTblDTO();

                            SubCateTblDTO.CategoryId = Convert.ToInt32(editDt.Rows[0]["CategoryId"].ToString());
                            SubCateTblDTO.SubCategory = editDt.Rows[0]["SubCategory"].ToString();
                            SubCateTblDTO.IconPath = editDt.Rows[0]["Icon"].ToString();
                            SubCateTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            SubCateTblDTO.SubCategoryId = Convert.ToInt32(editDt.Rows[0]["SubCategoryId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",SubCateTblDTO}
                            };
                        }
                    }

                }
                else
                {
                    return new Dictionary<string, object>(){
                        {"error",  returnresponse["error"] }
                    };
                }
                return returnresponse;

            }
            catch (Exception ex)
            {

                //throw;

                return new Dictionary<string, object>()
                {
                    {"error",ex.ToString() }
                };
            }


        }
        // 2.End Select SubCategory_________________________________

        // 3.Start Select SubCategory using List_________________________________
        public async Task<Dictionary<string, object>> GetSubCategoryList()
        {
            // throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From SubCategoryTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<SubCategoryTblDTO> SubCateList = new List<SubCategoryTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            SubCateList.Add(new SubCategoryTblDTO()
                            {
                                SubCategoryId = Convert.ToInt32(row["SubCategoryId"]),
                                CategoryId =  Convert.ToInt32(row["CategoryId"].ToString()),
                                SubCategory = row["SubCategory"].ToString(),
                                IconPath = row["Icon"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                         
                        }

                        return new Dictionary<string, object>()
                            {
                                {"SubCateList",SubCateList }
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
        // 3.End Select SubCategory using List_________________________________

        // 4.Start Update SubCategory_________________________________
        public async Task<string> UpdateSubCategory(int SubCateId, SubCategoryTblDTO Model)
        {
            // throw new NotImplementedException();
            try
            {

                if (SubCateId == 0)
                
                    return "SubCategoryId is Zero";
             

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from SubCategoryTbl Where SubCategory=@SubCate and SubCategoryId=@SubCateId", new SqlParameter[] {
                    new SqlParameter("@SubCate",Model.SubCategory),
                    new SqlParameter("@SubCateId",SubCateId)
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

                if (Model.Icon != null)
                {
                    string ImgName = DateTime.Now.ToString("ddMMyyyyhhmmssfff");
                    string Ext = Path.GetExtension(Model.Icon.FileName);
                    string NewName = ImgName + Ext;

                    FileStream fs = new FileStream(Path.Combine(webHostEnvironment.WebRootPath, "img", NewName), FileMode.Create);
                    Model.Icon.CopyTo(fs);
                    fs.Close();
                    Model.IconPath = "/img/" + NewName;
                }

                var returnResponse = await db.InsertUpdateDelete("Update SubCategoryTbl Set CategoryId=@CategoryId,SubCategory=@SubCategory,Icon=@Icon,Status=@Status Where SubCategoryId=@SubCateId", new SqlParameter[] {
                    new SqlParameter("@CategoryId",Model.CategoryId),
                    new SqlParameter("@SubCategory",Model.SubCategory),
                    new SqlParameter("@Icon",Model.IconPath),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@SubCateId",SubCateId)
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
        // 4.End Update SubCategory_________________________________

        // 5.Start Delete SubCategory_________________________________
        public async Task<string> DeleteSubCategory(int SubCateId)
        {
            //throw new NotImplementedException();

            try
            {

                if (SubCateId == 0)
                {
                    return "SubCateId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from SubCategoryTbl where SubCategoryId=@SubCateId", new SqlParameter[]
                {
                    new SqlParameter("@SubCateId",SubCateId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your SubCategoryTbl Selected Data Successfully Delete.";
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
        // 5.End Delete SubCategory_________________________________
    }
}
