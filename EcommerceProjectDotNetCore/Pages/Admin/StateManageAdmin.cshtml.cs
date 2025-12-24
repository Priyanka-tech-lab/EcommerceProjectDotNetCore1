using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using EcommerceProjectDotNetCore.Model;
using EcommerceProjectDotNetCore.NTier;
using EcommerceProjectDotNetCore.DAL;
using System.Data;

namespace EcommerceProjectDotNetCore.Pages.Admin
{
    public class StateManageAdminModel : PageModel
    {
        private readonly IStateTblServices sdb;


        public StateManageAdminModel(IStateTblServices sdb)
        {
            this.sdb = sdb;
        }

        [BindProperty]
        public StateTblDTO StateTblDTO { get; set; }

        public List<StateTblDTO> StateList { get; set; }

        public string Message { get; set; }

        public string Error { get; set; }


        public async Task FillGrid()
        {
            var ResponseData = await sdb.GetStateList();
            if (ResponseData != null)
            {
                if (ResponseData.ContainsKey("StateList"))
                {
                    StateList = (List<StateTblDTO>)ResponseData["StateList"];
                }
            }
        }
        public async Task<IActionResult> OnGet()
        {
            await FillGrid();
            return Page();
        }

        public async Task<IActionResult> OnPostDelete(int DeleteId)
        {
            var ResponseData = await sdb.DeleteState(DeleteId);
            {
                if (!string.IsNullOrEmpty(ResponseData))
                {
                    Message = ResponseData;
                }
                await FillGrid();
                return Page();
            }

        }
    }
}
