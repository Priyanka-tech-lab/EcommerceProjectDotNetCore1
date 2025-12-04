using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class CityTblDTO
    {
        // 1.Start :- ________________________________________________CityId
        public int CityId { get; set; }
        // 1.End :- CityId

        // 2.Start :- ________________________________________________CountryId (Foreign Key)
        [Required(ErrorMessage = "Please Select Country")]
        public int CountryId { get; set; }
        // 2.End :- CountryId (Foreign Key)


        // 3.Start :- ________________________________________________StateId (Foreign Key)
        [Required(ErrorMessage = "Please Select State")]
        public int StateId { get; set; }
        // 3.End :- StateId (Foreign Key)

        // 4.Start :- ________________________________________________City Name
        [Required(ErrorMessage = "Please Enter City Name")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "Please Enter City Name Alphabetic 1 to 50 size")]
        public string? CityName { get; set; }
        // 4.End :- City Name


        // 5.Start :- ________________________________________________City Code
        [Required(ErrorMessage = "Please Enter City Code")]
        [RegularExpression(@"^[A-Z]{2,5}$", ErrorMessage = "Please Enter Valid City Code (2 to 5 uppercase letters)")]
        public string? PinCode { get; set; }
        // 5.End :- City Code

        // 6.Start :- ________________________________________________Status
        [Required(ErrorMessage = "Please Enter Status")]
        public string? Status { get; set; }
        // 6.End :- Status

        // 7. ________________________________________________________________Start Entry date
        public DateTime EntryDate { get; set; }
        // 7. Start Entry date
    }
}
