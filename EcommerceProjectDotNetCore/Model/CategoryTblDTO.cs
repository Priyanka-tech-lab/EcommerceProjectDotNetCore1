using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class CategoryTblDTO
    {
      
        // 1.Start :- ________________________________________________CategoryId

        public int CategoryId { get; set; }
        // 1.End :- CategoryId

        // 2.Start :-____________________________________________________ Category
        [Required(ErrorMessage = "Please Enter Category")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "please Enter Category Alphabetic 1 to 50 size")]

        public string? Category { get; set; }
        // 2.End :- Category

        // 3.Start :- ______________________________________________________Icon

        [Required(ErrorMessage = "Please Enter Image/Icon")]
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
