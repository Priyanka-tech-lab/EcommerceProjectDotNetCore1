using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class CountryTblDTO
    {
       
          

            // 1.Start :- ________________________________________________CategoryId

            public int CountryId { get; set; }
            // 1.End :- CountryId

            // 2.Start :- Country Name
            [Required(ErrorMessage = "Please Enter Country Name")]
            [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "please Enter Country Alphabetic 1 to 50 size")]

            public string? CountryName { get; set; }
            // 2.End :- Country Name


            // 3.start :- ________________________________________________country code
            [Required(ErrorMessage = "please enter country code")]
            [RegularExpression(@"^[A-Z]{2,5}$", ErrorMessage = "Please Enter Valid Country Code (2 to 5 uppercase letters)")]

            public string? CountryCode { get; set; }
            // 3.end :- country code

           


            // 4.Start :- _______________________________________________________Status
            [Required(ErrorMessage = "Please Enter Status")]
            public string? Status { get; set; }
            // 4.Start :- Status

           // 5. ________________________________________________________________Start Entry date
           public DateTime EntryDate { get; set; }
           // 5. Start Entry date


             public string CountryPhoneCode { get; set; }
 

    }
}
