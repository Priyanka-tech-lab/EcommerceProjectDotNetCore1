using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class SpecificationTypeTblDTO
    {
        // 1.Start :- SpecificationTypeId

        public int SpecificationId { get; set; }
        // 1.End :- SpecificationTypeId

        // 2.Start :- Specification Name
        [Required(ErrorMessage = "Please Enter Specification ")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "please Enter Specification Alphabetic 1 to 50 size")]

        public string? SpecificationName { get; set; }
        // 2.End :- Specification

        // 3.Start :- _______________________________________________________Value
        [Required(ErrorMessage = "Please Enter Specification Type")]
        public string? SpecificationType { get; set; }
        // .Start :- Value


        // 3.Start :- _______________________________________________________Status
        [Required(ErrorMessage = "Please Enter Status")]
        public string? Status { get; set; }
        // .Start :- Status

        // 4. ________________________________________________________________Start Entry date
        public DateTime EntryDate { get; set; }
        // 4. Start Entry date
    }
}
