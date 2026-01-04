
using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;




namespace EcommerceProjectDotNetCore.NTier
{
    public interface IBrandServices
    {
        Task<string> AddBrand(BrandTblDTO Model);

        Task<string> UpdateBrand(int BranddId, BrandTblDTO Model);

        Task<string> DeleteBrand(int BranddId);
        Task<Dictionary<string, object>> GetByBrandId(int BranddId);
        Task<Dictionary<string, object>> GetBrandList();
    }


    public class BrandTblServices : IBrandServices
    {
        private readonly DbConnector db;
        private readonly IWebHostEnvironment webHostEnvironment;

        public BrandTblServices(DbConnector db, IWebHostEnvironment webHostEnvironment)
        {
            this.db = db;
            this.webHostEnvironment = webHostEnvironment;
        }


        //1. Start Insert Brand _________________________________
        public async Task<string> AddBrand(BrandTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if category already exist
                var Data = await db.GetData("Select * from BrandTbl Where Brand = @Brand", new SqlParameter[]
                {
                    new SqlParameter("@Brand",Model.Brand)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Brand Id is Allready Exist.";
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
                var returnResponse = await db.InsertUpdateDelete("Insert into BrandTbl values(@Brand,@Icon,@Status,GETDATE())", new SqlParameter[] {
                    new SqlParameter("@Brand",Model.Brand),
                    new SqlParameter("@Icon",Model.IconPath),
                    new SqlParameter("@Status",Model.Status),
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Brand Successfully Inserted.";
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


        // 2.Start Select Brand using _________________________________
        public async Task<Dictionary<string, object>> GetByBrandId(int BranddId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from BrandTbl Where BrandId=@BrandId", new SqlParameter[] {
                    new SqlParameter("@BrandId",BranddId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            BrandTblDTO BranddTblDTO = new BrandTblDTO();

                            BranddTblDTO.Brand = editDt.Rows[0]["Brand"].ToString();
                            BranddTblDTO.IconPath = editDt.Rows[0]["Icon"].ToString();
                            BranddTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            BranddTblDTO.BrandId = Convert.ToInt32(editDt.Rows[0]["BrandId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",BranddTblDTO}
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


        // 3.Start Select Brand _________________________________
        public async Task<Dictionary<string, object>> GetBrandList()
        {
            //throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From BrandTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<BrandTblDTO> BrandList = new List<BrandTblDTO>();
                     
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            BrandList.Add(new BrandTblDTO()
                            {
                                BrandId = Convert.ToInt32(row["BrandId"]),
                                Brand = row["Brand"].ToString(),
                                IconPath = row["Icon"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                            
                        }
                        return new Dictionary<string, object>()
                            {
                                {"BrandList",BrandList }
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

        // 4.Start Update Brand _________________________________
        public async Task<string> UpdateBrand(int BranddId, BrandTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {

                if (BranddId == 0)
                {
                    return "BrandId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from BrandTbl Where Brand=@Brand and BrandId!=@BrandId", new SqlParameter[] {
                    new SqlParameter("@Brand",Model.Brand),
                    new SqlParameter("@BrandId",BranddId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Brand Id is Allready Exist.";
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
                var returnResponse = await db.InsertUpdateDelete("Update BrandTbl Set Brand=@Brand,Icon=@Icon,Status=@Status Where BrandId=@BrandId", new SqlParameter[] {
                    new SqlParameter("@Brand",Model.Brand),
                    new SqlParameter("@Icon",Model.IconPath),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@BrandId",BranddId)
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

        // 5.Start Delete Brand
        public async Task<string> DeleteBrand(int BranddId)
        {
            // throw new NotImplementedException();

            try
            {

                if (BranddId == 0)
                {
                    return "Brand id is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from BrandTbl where BrandId=@Brandid", new SqlParameter[]
                {
                    new SqlParameter("@Brandid",BranddId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your BrandTbl Selected Data Successfully Delete.";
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
