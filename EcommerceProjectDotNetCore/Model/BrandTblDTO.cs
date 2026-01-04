using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class BrandTblDTO
    {
        // 1.Start :- ________________________________________________BrandId

        public int BrandId { get; set; }
        // 1.End :- BrandId

        // 2.Start :- Brand
        [Required(ErrorMessage = "Please Enter Brand")]
       // [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "please Enter Brand Alphabetic 1 to 50 size")]

        public string? Brand { get; set; }
        // 2.End :- Brand

        // 3.Start :- ______________________________________________________Icon

      //  [Required(ErrorMessage = "Please Enter Image/Icon")]
        public IFormFile? Icon { get; set; }
        // 3.Start :- Icon

        // 4.Start :- ___________________________________________________Icon Path
        public string? IconPath { get; set; }
        // 4.End :- Icon Path

        // 5.Start :- _______________________________________________________Status
        [Required(ErrorMessage = "Please Enter Status")]
        public string? Status { get; set; }
        // 5.Start :- Status

        // 6. ________________________________________________________________Start Entry date
        public DateTime EntryDate { get; set; }
        // 6. Start Entry date
    }
}
