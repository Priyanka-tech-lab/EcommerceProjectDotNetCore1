using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class ThirdCategoryTblDTO
    {
        // Start :- ________________________________________________ThirdCategoryId

        public int ThirdCategoryId { get; set; }
        // End :- ________________________________________________ThirdCategoryId



        // Start :- ________________________________________________CategoryId
        [Required(ErrorMessage = "Please Enter CategoryId")]
        public int? CategoryId { get; set; }
        // End :- _________________________________________________CategoryId


        // Start :- ________________________________________________SubCategoryId
         [Required(ErrorMessage = "Please Enter SubCategoryId")]
         public int SubCategoryId { get; set; }
        // End :- _________________________________________________SubCategoryId


        // Start :- ________________________________________________ThirdCategory
        [Required(ErrorMessage = "Please Enter Third Category")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "Please Enter Third Category Alphabetic 1 to 50 size")]
        public string? ThirdCategory { get; set; }
        // End :- _________________________________________________ThirdCategory


        // Start :- ________________________________________________Icon
        [Required(ErrorMessage = "Please Upload Image/Icon")]
        public IFormFile? Icon { get; set; }
        // End :- _________________________________________________Icon


        // Start :- ________________________________________________IconPath
        public string? IconPath { get; set; }
        // End :- _________________________________________________IconPath


        // Start :- ________________________________________________Status
        [Required(ErrorMessage = "Please Enter Status")]
        public string? Status { get; set; }
        // End :- _________________________________________________Status

        // . ________________________________________________________________Start Entry date
        public DateTime EntryDate { get; set; }
        // . Start Entry date

    }
}
