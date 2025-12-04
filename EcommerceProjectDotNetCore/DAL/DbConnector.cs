using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;



namespace EcommerceProjectDotNetCore.DAL
{
    public class DbConnector
    {
        private readonly IConfiguration configuration;
        private readonly string connectionString;

        public DbConnector(IConfiguration configuration)
        {
            this.configuration = configuration;
            connectionString = configuration.GetConnectionString("dbCon");
            
        }
       private async Task<SqlConnection> GetConnection()
        {
            //return new SqlConnection(connectionString);

            SqlConnection con = new SqlConnection(connectionString);
            await con.OpenAsync(); 
            return con;
        }


        //_______________________________________________________________________________ START :- FOR SELECT
        public async Task<Dictionary<string, object>> GetData(string SQLQuery, SqlParameter[]? parameters = null)
        {
            try
            {
                using (SqlConnection con = await GetConnection())
                using (SqlCommand cmd = new SqlCommand(SQLQuery, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);

                    }
                    DataTable dt = new DataTable();
                    
                        da.Fill(dt);
                        return new Dictionary<string, object>()
                        {
                            {"Data",dt}
                        };
                    
                }

            }
            catch (Exception Ex)
            {

                //throw;
                return new Dictionary<string, object>()
                        {
                            {"Error",Ex.ToString()}
                        };
            }
        }
        //_______________________________________________________________________________ END :- FOR SELECT


        // _______________________________________________________________________________START :- FOR INSERT

        public async Task<Dictionary<string, object>> InsertUpdateDelete(string SQLQuery, SqlParameter[]? parameters = null)
        {
            try
            {
                using (SqlConnection con = await GetConnection())
                using (SqlCommand cmd = new SqlCommand(SQLQuery, con))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);

                    }
                    //con.Open();
                    int Rows = await cmd.ExecuteNonQueryAsync();
                    //con.Close();

                    if (Rows > 0)
                    {
                        return new Dictionary<string, object>()
                        {
                            {"Status" , "Success" }
                        };
                    }
                    else
                    {
                        return new Dictionary<string, object>()
                        {
                            {"Status" , "No Data" }
                        };
                    }

                }

            }
            catch (Exception Ex)
            {

                //throw;
                return new Dictionary<string, object>
                        {
                            {"Error",Ex.ToString()}
                        };
            }
        }



        // _______________________________________________________________________________END :- FOR INSERT
    }
}
