using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class SpecificationOptionTblDTO
    {
        // 1.Start :- SpecificationOptionId

        public int SpecificationOptionId { get; set; }
        // 1.End :- SpecificationOptionId

        // 2.Start :- Specification Id

        [Required(ErrorMessage = "Please Enter SpecificationName ")]
        public string? SpecificationName { get; set; }
        // 2.End :- Specification Id

        // 3.Start :- _______________________________________________________Value
        [Required(ErrorMessage = "Please Enter Value")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "please Enter value Alphabetic 1 to 50 size")]
        public string? Value { get; set; }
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
