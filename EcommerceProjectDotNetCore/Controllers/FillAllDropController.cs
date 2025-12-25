using EcommerceProjectDotNetCore.DAL;
using EcommerceProjectDotNetCore.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EcommerceProjectDotNetCore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FillAllDropController : ControllerBase
    {

        //------
        DbConnector dbConnector;

        public FillAllDropController(DbConnector dbConnector)
        {
            this.dbConnector = dbConnector;
        }
        //------
        // GET: api/<FillAllDropController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<FillAllDropController>/5
        [HttpGet("{id}")]

     
        public async Task<List<SelectListItem>> Get(int id)
        {
            // return "value";

            // Start :-Add SubCategory using Category
            List<SelectListItem> SubCategoryList = new List<SelectListItem>();

            var ResponseData = await dbConnector.GetData("select * from SubCategoryTbl where CategoryId=@cid",new SqlParameter[]
            {
                new SqlParameter("@cid",id)
            });

            if (ResponseData.ContainsKey("Data"))
            {
                DataTable dt = ResponseData["Data"] as DataTable;

                if (dt != null)
                {
                   
                    foreach (DataRow Row in dt.Rows)
                    {
                        SubCategoryList.Add(new SelectListItem()
                        {
                            Value = Row["SubCategoryId"].ToString(),
                            Text = Row["SubCategory"].ToString(),
                        });
                    }
                }
            }
            return SubCategoryList;

            // End :-Add SubCategory using Category

           

        }

        // POST api/<FillAllDropController>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<FillAllDropController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<FillAllDropController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }


        // Start :-  Fill thirdCategory using SubCategory___________________________________________________________
        [HttpGet("tcatfill/{Sid}")]
        //[Route("api/getthirdcategory/{subCategoryId}")]

        public async Task<List<SelectListItem>> Getthird(int Sid)
        {


            List<SelectListItem> ThirdCategoryList = new List<SelectListItem>();

            var ResponseDataT = await dbConnector.GetData("select * from ThirdCategoryTbl where SubCategoryId=@tid", new SqlParameter[]
            {
                 new SqlParameter("@tid",Sid)
            });

            if (ResponseDataT.ContainsKey("Data"))
            {
                DataTable dt = ResponseDataT["Data"] as DataTable;

                if (dt != null)
                {

                    foreach (DataRow Row in dt.Rows)
                    {
                        ThirdCategoryList.Add(new SelectListItem()
                        {
                            Value = Row["ThirdCategoryId"].ToString(),
                            Text = Row["ThirdCategory"].ToString(),
                        });
                    }
                }
            }
            return ThirdCategoryList;


        }

        // End :- Fill thirdCategory using SubCategory________________________________________________________________




        // Start :- Fill State using country in city form ___________________________________________________________
        [HttpGet("Cityfill/{id}")]

        public async Task<List<SelectListItem>> GetState(int id)
        {
            // return "value";

            // Start :-Add SubCategory using Category
            List<SelectListItem> StateList = new List<SelectListItem>();

            var ResponseData = await dbConnector.GetData("select * from StateTbl where CountryId=@cid", new SqlParameter[]
            {
          new SqlParameter("@cid",id)
            });

            if (ResponseData.ContainsKey("Data"))
            {
                DataTable dt = ResponseData["Data"] as DataTable;

                if (dt != null)
                {

                    foreach (DataRow Row in dt.Rows)
                    {
                        StateList.Add(new SelectListItem()
                        {
                            Value = Row["StateId"].ToString(),
                            Text = Row["StateName"].ToString(),
                        });
                    }
                }
            }
            return StateList;

            // End :-Add SubCategory using Category



        }






        // End :- Fill State using country in city form ______________________________________________________________



        //---------------------------------------------------------------------------------------------



        // Start :-  Fill CITY using sTATE
        [HttpGet("areafill/{id}")]

        //[Route("api/getthirdcategory/{subCategoryId}")]

        public async Task<List<SelectListItem>> GetCity(int id)
        {


            List<SelectListItem> CityList = new List<SelectListItem>();

            var ResponseDataT = await dbConnector.GetData("select * from CityTbl where StateId=@sid", new SqlParameter[]
            {
                 new SqlParameter("@sid",id)
            });

            if (ResponseDataT.ContainsKey("Data"))
            {
                DataTable dt = ResponseDataT["Data"] as DataTable;

                if (dt != null)
                {

                    foreach (DataRow Row in dt.Rows)
                    {
                        CityList.Add(new SelectListItem()
                        {
                            Value = Row["CityId"].ToString(),
                            Text = Row["CityName"].ToString(),
                        });
                    }
                }
            }
            return CityList;


        }

        // End :- Fill CITY using sTATE ________________________________________________________________

        //---------------------------------------------------------------------------------------------



        //[HttpPut("tcat/{tid}")]
        //public IActionResult Puttcat(int tid)
        //{
        //    return Ok($"put by rout {tid}");
        //}
    }
}
