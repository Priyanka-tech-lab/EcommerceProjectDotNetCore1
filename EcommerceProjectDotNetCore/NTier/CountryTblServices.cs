

using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;



namespace EcommerceProjectDotNetCore.NTier
{
    public interface ICountryTblServices
    {
        Task<string> AddCountry(CountryTblDTO Model);

        Task<string> UpdateCountry(int CounId, CountryTblDTO Model);

        Task<string> DeleteCountry(int CounId);
        Task<Dictionary<string, object>> GetByCountryId(int CounId);
        Task<Dictionary<string, object>> GetCountryList();
    }


    public class CountryTblServices : ICountryTblServices
    {
        private readonly DbConnector db;

        public CountryTblServices(DbConnector db)
        {
            this.db = db;
        }

        //1. Start Insert Brand _________________________________
        public async Task<string> AddCountry(CountryTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if category already exist
                var Data = await db.GetData("Select * from CountryTbl Where CountryName = @CountryName", new SqlParameter[]
                {
                    new SqlParameter("@CountryName",Model.CountryName)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Country Id is Allready Exist.";
                        }
                    }
                }

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // for if category already exist
                var returnResponse = await db.InsertUpdateDelete("Insert into CountryTbl values(@CountryName,@CountryCode,@CountryPhoneCode,@Status,GETDATE())", new SqlParameter[] {
                 
                    new SqlParameter("@CountryName",Model.CountryName),
                    new SqlParameter("@CountryCode",Model.CountryCode),
                    new SqlParameter("@CountryPhoneCode",Model.CountryPhoneCode),
                    new SqlParameter("@Status",Model.Status),
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your Country Successfully Inserted.";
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
        public async Task<Dictionary<string, object>> GetByCountryId(int CounId)
        {
            // throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from CountryTbl Where CountryId=@CountryId", new SqlParameter[] {
                    new SqlParameter("@CountryId",CounId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            CountryTblDTO CountryyTblDTO = new CountryTblDTO();

                            CountryyTblDTO.CountryName = editDt.Rows[0]["CountryName"].ToString();
                            CountryyTblDTO.CountryCode = editDt.Rows[0]["CountryCode"].ToString();
                            CountryyTblDTO.CountryPhoneCode = Convert.ToInt32(editDt.Rows[0]["CountryPhoneCode"].ToString());
                            CountryyTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            CountryyTblDTO.CountryId = Convert.ToInt32(editDt.Rows[0]["CountryId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",CountryyTblDTO}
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
        public async Task<Dictionary<string, object>> GetCountryList()
        {
            //throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From CountryTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<CountryTblDTO> CountryList = new List<CountryTblDTO>();

                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            CountryList.Add(new CountryTblDTO()
                            {
                                CountryId = Convert.ToInt32(row["CountryId"]),
                                CountryName = row["CountryName"].ToString(),
                                CountryCode = row["CountryCode"].ToString(),
                                CountryPhoneCode = Convert.ToInt32(row["CountryPhoneCode"].ToString()),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                           
                        }
                        return new Dictionary<string, object>()
                            {
                                {"CountryList", CountryList}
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
        public async Task<string> UpdateCountry(int CountryyId, CountryTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {

                if (CountryyId == 0)
                {
                    return "CountryId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from CountryTbl Where CountryName=@CountryName and CountryId=@CountryId", new SqlParameter[] {
                    new SqlParameter("@CountryName",Model.CountryName),
                    new SqlParameter("@CountryId",CountryyId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This Country Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                var returnResponse = await db.InsertUpdateDelete("Update CountryTbl Set CountryName=@CountryName,CountryCode=@CountryCode,CountryPhoneCode=@CountryPhoneCode,Status=@Status Where CountryId=@CountryId", new SqlParameter[] {
                        new SqlParameter("@CountryName",Model.CountryName),
                        new SqlParameter("@CountryCode",Model.CountryCode),
                        new SqlParameter("@CountryPhoneCode",Model.CountryPhoneCode),
                        new SqlParameter("@Status",Model.Status),
                        new SqlParameter("@CountryId",CountryyId)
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
        public async Task<string> DeleteCountry(int CountryyId)
        {
            // throw new NotImplementedException();

            try
            {

                if (CountryyId == 0)
                {
                    return "Country id is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from CountryTbl where CountryId=@Countryid", new SqlParameter[]
                {
                    new SqlParameter("@Countryid",CountryyId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your CountryTbl Selected Data Successfully Delete.";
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
