using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class StateTblDTO
    {
      
            // 1.Start :- ________________________________________________StateId
            public int StateId { get; set; }
            // 1.End :- StateId


          

            // 2.Start :- ________________________________________________CountryId (Foreign Key)
            [Required(ErrorMessage = "Please Select Country")]
            public int CountryId { get; set; }
            // 2.End :- CountryId (Foreign Key)

            // 3.Start :- ________________________________________________State Name
            [Required(ErrorMessage = "Please Enter State Name")]
            [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "Please Enter State Name Alphabetic 1 to 50 size")]
             public string? StateName { get; set; }
            // 3.End :- State Name

        // 4.Start :- ________________________________________________State Code
        [Required(ErrorMessage = "Please Enter State Code")]
            [RegularExpression(@"^[A-Z]{2,5}$", ErrorMessage = "Please Enter Valid State Code (2 to 5 uppercase letters)")]
            public string? StateCode { get; set; }
            // 4.End :- State Code

            // 5.Start :- ________________________________________________Status
            [Required(ErrorMessage = "Please Enter Status")]
            public string? Status { get; set; }
              // 5.End :- Status

            // 6. ________________________________________________________________Start Entry date
            public DateTime EntryDate { get; set; }
            // 6. Start Entry date


    }
}
