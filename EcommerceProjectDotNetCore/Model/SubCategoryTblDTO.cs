using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class SubCategoryTblDTO
    {

        // Start :- ________________________________________________SubCategoryId

        public int SubCategoryId { get; set; }
        // End :- ________________________________________________SubCategoryId



        // Start :- ________________________________________________SubCategory
        [Required(ErrorMessage = "Please Enter SubCategory")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "please Enter SubCategory Alphabetic 1 to 50 size")]

        public string? SubCategory { get; set; }
        // End :- ___________________________________________________SubCategory


        // Start :- _______________________________________________________Category Id
        [Required(ErrorMessage = "Please Enter Category")]
        public string? CategoryId { get; set; }
        // End :- ________________________________________________________Category

        // Start :- ______________________________________________________Icon

        [Required(ErrorMessage = "Please Enter Image/Icon")]
        public IFormFile? Icon { get; set; }
        // Start :- Icon

        // Start :- ___________________________________________________Icon Path
        public string? IconPath { get; set; }
        // End :- Icon Path

        // Start :- _______________________________________________________Status
        [Required(ErrorMessage = "Please Enter Status")]
        public string? Status { get; set; }
        // Start :- ________________________________________________________Status

        // 6. ________________________________________________________________Start Entry date
        public DateTime EntryDate { get; set; }
        // 6. Start Entry date
    }
}
