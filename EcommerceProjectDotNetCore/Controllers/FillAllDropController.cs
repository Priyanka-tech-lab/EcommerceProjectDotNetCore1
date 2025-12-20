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
    }
}
