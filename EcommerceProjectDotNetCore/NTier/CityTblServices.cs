using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;






namespace EcommerceProjectDotNetCore.NTier
{
    public interface ICityTblServices
    {
        Task<string> AddCity(CityTblDTO Model);

        Task<string> UpdateCity(int CityPId, CityTblDTO Model);

        Task<string> DeleteCity(int CityPId);
        Task<Dictionary<string, object>> GetByCityId(int CityPId);
        Task<Dictionary<string, object>> GetCityList();
    }

    public class CityTblServices : ICityTblServices
    {
        private readonly DbConnector db;

        public CityTblServices(DbConnector db)
        {
            this.db = db;

        }



        //1. Add
        public async Task<string> AddCity(CityTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if subcategory already exist
                var Data = await db.GetData("Select * from CityTbl Where CityName = @CityName", new SqlParameter[]
                {
                    new SqlParameter("@CityName",Model.CityName)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This City Id is Allready Exist.";
                        }
                    }
                }

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // for if category already exist
                var returnResponse = await db.InsertUpdateDelete("Insert into CityTbl values(@CountryId,@StateId,@CityName,@PinCode,@Status,GETDATE())", new SqlParameter[] {
                 new SqlParameter("@CountryId",Model.CountryId),
                 new SqlParameter("@StateId",Model.StateId),
                 new SqlParameter("@CityName",Model.CityName),
                 new SqlParameter("@PinCode",Model.PinCode),
                 new SqlParameter("@Status",Model.Status),
      });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your City Successfully Inserted.";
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

        //2. select by Id
        public async Task<Dictionary<string, object>> GetByCityId(int CityPId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from CityTbl Where CityId=@CityId", new SqlParameter[] {
                    new SqlParameter("@CityId",CityPId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            CityTblDTO CityTTblTblDTO = new CityTblDTO();

                            CityTTblTblDTO.CountryId = Convert.ToInt32(editDt.Rows[0]["CountryId"]);
                            CityTTblTblDTO.StateId = Convert.ToInt32(editDt.Rows[0]["StateId"]);
                            CityTTblTblDTO.CityName = editDt.Rows[0]["CityName"].ToString();
                            CityTTblTblDTO.PinCode = editDt.Rows[0]["PinCode"].ToString();
                            CityTTblTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            CityTTblTblDTO.CityId = Convert.ToInt32(editDt.Rows[0]["CityId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",CityTTblTblDTO}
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
        //3.City List select
        public async Task<Dictionary<string, object>> GetCityList()
        {
            //throw new NotImplementedException();


            try
            {

                var returnResponse = await db.GetData("select * From CityTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<CityTblDTO> CityList = new List<CityTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            CityList.Add(new CityTblDTO()
                            {
                                CityId = Convert.ToInt32(row["CityId"]),
                                CountryId = Convert.ToInt32(row["CountryId"]),
                                StateId = Convert.ToInt32(row["StateId"]),
                                CityName = row["CityName"].ToString(),
                                PinCode = row["PinCode"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                        }

                        return new Dictionary<string, object>()
                            {
                                {"CityList",CityList}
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

        //4. Update city
        public async Task<string> UpdateCity(int CityPId, CityTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {

                if (CityPId == 0)
                {
                    return "CityId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from CityTbl Where CityName=@CityName and CityId=@CityId", new SqlParameter[] {
                    new SqlParameter("@CityName",Model.CityName),
                    new SqlParameter("@CityId",CityPId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This City Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                var returnResponse = await db.InsertUpdateDelete("Update CityTbl Set CountryId=@CountryId,StateId=@StateId,CityName=@CityName,PinCode=@PinCode,Status=@Status Where CityId=@CityId", new SqlParameter[] {
                    new SqlParameter("@CountryId",Model.CountryId),
                    new SqlParameter("@StateId",Model.StateId),
                    new SqlParameter("@CityName",Model.CityName),
                    new SqlParameter("@PinCode",Model.PinCode),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@CityId",CityPId)
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your City Successfully Updated.";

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

        // Delete City
        public async Task<string> DeleteCity(int CityPId)
        {
            //throw new NotImplementedException();

            try
            {

                if (CityPId == 0)
                {
                    return "CityId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from CityTbl where CityId=@CityId", new SqlParameter[]
                {
                    new SqlParameter("@CityId",CityPId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your CityTbl Selected Data Successfully Delete.";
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
