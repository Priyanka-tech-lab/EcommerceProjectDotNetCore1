using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class ProductTblDTO
    {
        // Start :- ________________________________________________Product Id

        public int ProductId { get; set; }
        // End :- ________________________________________________ProductId



        // Start :- ________________________________________________CategoryId
        [Required(ErrorMessage = "Please Enter CategoryId")]
        public string? CategoryId { get; set; }
        // End :- _________________________________________________CategoryId


        // Start :- ________________________________________________SubCategoryId
        [Required(ErrorMessage = "Please Enter SubCategoryId")]
        public int SubCategoryId { get; set; }
        // End :- _________________________________________________SubCategoryId


        // Start :- ________________________________________________ThirdCategoryId
        [Required(ErrorMessage = "Please Enter Third CategoryId")]   
        public string? ThirdCategoryId { get; set; }
        // End :- _________________________________________________ThirdCategoryId


        // Start :- ________________________________________________Product
        [Required(ErrorMessage = "Please Enter Third Product")]
        public string? Name { get; set; }
        // End :- _________________________________________________Product


        // Start :- ________________________________________________Price
        [Required(ErrorMessage = "Please Enter Third Price")]
        public int? Price { get; set; }
        // End :- _________________________________________________Price

        // Start :- ________________________________________________BrandId
        [Required(ErrorMessage = "Please Enter BrandId")]
        public int? BrandId { get; set; }
        // End :- _________________________________________________BrandId

        // Start :- ________________________________________________Description
        [Required(ErrorMessage = "Please Enter Description")]
        public string? Description { get; set; }
        // End :- _________________________________________________Description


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
