using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;



namespace EcommerceProjectDotNetCore.NTier
{

    public interface IAreaTblServices
    {
        Task<string> AddArea(AreaTblDTO Model);

        Task<string> UpdateAreaTbl(int AreaPId, AreaTblDTO Model);

        Task<string> DeleteArea(int AreaPId);
        Task<Dictionary<string, object>> GetByAreaId(int AreaPId);
        Task<Dictionary<string, object>> GetAreaList();
    }

    public class AreaTblServices : IAreaTblServices
    {
        private readonly DbConnector db;
        private readonly IWebHostEnvironment webHostEnvironment;

        public AreaTblServices(DbConnector db, IWebHostEnvironment webHostEnvironment)
        {
            this.db = db;
            this.webHostEnvironment = webHostEnvironment;
        }


        // start :- insert AreaTbl _________________________________________________________________________________________
        public async Task<string> AddArea(AreaTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if Area already exist
                var Data = await db.GetData("Select * from AreaTbl Where AreaName = @AreaName", new SqlParameter[]
                {
              new SqlParameter("@AreaName",Model.AreaName)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Area Id is Allready Exist.";
                        }
                    }
                }

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // for if category already exist

             
           var returnResponse = await db.InsertUpdateDelete("Insert into AreaTbl values(@CountryId,@StateId,@CityId,@AreaName,@Status,GETDATE())", new SqlParameter[] {


           new SqlParameter("@CountryId",Model.CountryId),
           new SqlParameter("@StateId",Model.StateId),
           new SqlParameter("@CityId",Model.CityId),
           new SqlParameter("@AreaName",Model.AreaName),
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
        // end :- insert AreaTbl _________________________________________________________________________________________


        // start :- delete AreaTbl _________________________________________________________________________________________
        public async Task<string> DeleteArea(int AreaPId)
        {
            // throw new NotImplementedException();

            try
            {

                if (AreaPId == 0)
                {
                    return "AreaPId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from AreaTbl where AreaId=@areaid", new SqlParameter[]
                {
                    new SqlParameter("@areaid",AreaPId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your AreaTbl Selected Data Successfully Delete.";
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
        // end :- delete AreaTbl _________________________________________________________________________________________


        // .Start Select Area using _________________________________
        public async Task<Dictionary<string, object>> GetAreaList()
        {
            // throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From AreaTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<AreaTblDTO> AreaList = new List<AreaTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            AreaList.Add(new AreaTblDTO()
                            {
                                AreaId = Convert.ToInt32(row["AreaId"]),

                               
                                CountryId = Convert.ToInt32(row["CountryId"]),
                                StateId = Convert.ToInt32(row["StateId"]),
                                CityId = Convert.ToInt32(row["CityId"]),
                                AreaName = row["AreaName"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });


                        }
                        return new Dictionary<string, object>()
                            {
                               {"AreaList", AreaList }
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
        // .End Select Area using _________________________________

        // .Start Select Area by ID using _________________________________
        public async Task<Dictionary<string, object>> GetByAreaId(int AreaPId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from AreaTbl Where AreaId=@AreaId", new SqlParameter[] {
                    new SqlParameter("@AreaId",AreaPId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            AreaTblDTO AreaTblDTO = new AreaTblDTO();

                            AreaTblDTO.AreaId = Convert.ToInt32(editDt.Rows[0]["AreaId"]);
                            AreaTblDTO.CountryId = Convert.ToInt32(editDt.Rows[0]["CountryId"]);
                            AreaTblDTO.StateId = Convert.ToInt32(editDt.Rows[0]["StateId"]);
                            AreaTblDTO.CityId = Convert.ToInt32(editDt.Rows[0]["CityId"]);
                            AreaTblDTO.AreaName = editDt.Rows[0]["AreaName"].ToString();
                            AreaTblDTO.Status = editDt.Rows[0]["Status"].ToString();



                            return new Dictionary<string, object>() {
                                {"Model", AreaTblDTO}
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
        // .End Select Area by ID using _________________________________

        // start :- update AreaTbl _________________________________________________________________________________________
        public async Task<string> UpdateAreaTbl(int AreaPId, AreaTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {

                if (AreaPId == 0)
                {
                    return "AreaId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from AreaTbl Where AreaName=@AreaName and AreaId=@AreaId", new SqlParameter[] {
                    new SqlParameter("@AreaName",Model.AreaName),
                    new SqlParameter("@AreaId",AreaPId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Area Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }
                // Upload new image only if selected
              

                var returnResponse = await db.InsertUpdateDelete("Update AreaTbl Set CountryId=@CountryId,StateId=@StateId,CityId=@CityId,AreaName=@AreaName,Status=@Status Where AreaId=@AreaId", new SqlParameter[] {

                    new SqlParameter("@CountryId",Model.CountryId),
                
                     new SqlParameter("@StateId",Model.StateId),
                  
                    new SqlParameter("@CityId",Model.CityId),
                    new SqlParameter("@AreaName",Model.AreaName),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@AreaId",AreaPId)
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Area Successfully Updated.";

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
        // end :- update AreaTbl _________________________________________________________________________________________
    }
}
