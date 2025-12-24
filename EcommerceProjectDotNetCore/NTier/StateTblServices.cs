using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.Data.SqlClient;
using System.Data;


namespace EcommerceProjectDotNetCore.NTier
{
    public interface IStateTblServices
    {
        Task<string> AddState(StateTblDTO Model);

        Task<string> UpdateState(int StateIId, StateTblDTO Model);

        Task<string> DeleteState(int StateId);
        Task<Dictionary<string, object>> GetByStateId(int StateIId);
        Task<Dictionary<string, object>> GetStateList();
    }

    public class StateTblServices : IStateTblServices
    {
        private readonly DbConnector db;

        public StateTblServices(DbConnector db)
        {
            this.db = db;

        }


        //1. Start Insert State _________________________________
        public async Task<string> AddState(StateTblDTO Model)
        {
            //throw new NotImplementedException();

            try
            {
                if (Model == null)
                {
                    return "Model is Null";
                }

                // for if subcategory already exist
                var Data = await db.GetData("Select * from StateTbl Where StateName = @StateName", new SqlParameter[]
                {
                    new SqlParameter("@StateName",Model.StateName)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This State Id is Allready Exist.";
                        }
                    }
                }

                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                // for if category already exist
                var returnResponse = await db.InsertUpdateDelete("Insert into StateTbl values(@CountryId,@StateName,@StateCode,@Status,GETDATE())", new SqlParameter[] {
              
                 new SqlParameter("@CountryId",Model.CountryId),
                 new SqlParameter("@StateName",Model.StateName),
                 new SqlParameter("@StateCode",Model.StateCode),
                 new SqlParameter("@Status",Model.Status),
      });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your State Successfully Inserted.";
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

        // 2.Start Select State _________________________________
        public async Task<Dictionary<string, object>> GetByStateId(int StateIId)
        {
            //throw new NotImplementedException();

            try
            {
                var returnResponse = await db.GetData("Select * from StateTbl Where StateId=@StateId", new SqlParameter[] {
                    new SqlParameter("@StateId",StateIId)
                });
                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt != null)
                    {
                        if (editDt.Rows.Count > 0)
                        {
                            StateTblDTO StatePTblDTO = new StateTblDTO();

                            StatePTblDTO.CountryId = Convert.ToInt32(editDt.Rows[0]["CountryId"]);
                            StatePTblDTO.StateName = editDt.Rows[0]["StateName"].ToString();
                            StatePTblDTO.StateCode = editDt.Rows[0]["StateCode"].ToString();
                            StatePTblDTO.Status = editDt.Rows[0]["Status"].ToString();
                            StatePTblDTO.StateId = Convert.ToInt32(editDt.Rows[0]["StateId"].ToString());
                            return new Dictionary<string, object>() {
                                {"Model",StatePTblDTO}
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

        // 3.Start Select State using List _________________________________
        public async Task<Dictionary<string, object>> GetStateList()
        {
            // throw new NotImplementedException();

            try
            {

                var returnResponse = await db.GetData("select * From StateTbl");

                if (returnResponse.ContainsKey("Data"))
                {
                    DataTable editDt = (DataTable)returnResponse["Data"];
                    if (editDt.Rows.Count > 0)
                    {
                        List<StateTblDTO> StateList = new List<StateTblDTO>();
                        foreach (System.Data.DataRow row in editDt.Rows)
                        {
                            StateList.Add(new StateTblDTO()
                            {
                                CountryId = Convert.ToInt32(row["CountryId"]),
                                StateId = Convert.ToInt32(row["StateId"]),
                                StateName = row["StateName"].ToString(),
                                StateCode = row["StateCode"].ToString(),
                                Status = row["Status"].ToString(),
                                EntryDate = Convert.ToDateTime(row["EntryDate"])

                            });

                          
                        }
                        return new Dictionary<string, object>()
                            {
                                {"StateList",StateList }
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


        // 4.Start Update State _________________________________
        public async Task<string> UpdateState(int StateIId, StateTblDTO Model)
        {
            // throw new NotImplementedException();

            try
            {

                if (StateIId == 0)
                {
                    return "StateId is Zero";

                }

                if (Model == null)
                {
                    return "Model is null";
                }

                var Data = await db.GetData("Select * from StateTbl Where StateName=@StateName and StateId=@StateId", new SqlParameter[] {
                    new SqlParameter("@StateName",Model.StateName),
                    new SqlParameter("@StateId",StateIId)
                });

                if (Data.ContainsKey("Data"))
                {
                    DataTable dt = Data["Data"] as DataTable;
                    if (dt != null)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            return "This State Id is Allready Exist.";
                        }
                    }
                }
                else if (Data.ContainsKey("Error"))
                {
                    return Data["Error"].ToString();
                }

                var returnResponse = await db.InsertUpdateDelete("Update StateTbl Set CountryId=@CountryId,StateName=@StateName,StateCode=@StateCode,Status=@Status Where StateId=@StateId", new SqlParameter[] {
                    new SqlParameter("@CountryId",Model.CountryId),
                    new SqlParameter("@StateName",Model.StateName),
                    new SqlParameter("@StateCode",Model.StateCode),
                    new SqlParameter("@Status",Model.Status),
                    new SqlParameter("@StateId",StateIId)
                });
                if (returnResponse.ContainsKey("Status"))
                {
                    return "Your StateTbl Successfully Updated.";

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
        // 5.Start Delete State _________________________________
        public async Task<string> DeleteState(int StateId)
        {
            //throw new NotImplementedException();

            try
            {

                if (StateId == 0)
                {
                    return "StateId is Zero";
                }


                var returnResponse = await db.InsertUpdateDelete("Delete from StateTbl where StateId=@StateId", new SqlParameter[]
                {
                    new SqlParameter("@StateId",StateId)
                });

                if (returnResponse.ContainsKey("Status"))
                {
                    return " In Your StateTbl Selected Data Successfully Delete.";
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
