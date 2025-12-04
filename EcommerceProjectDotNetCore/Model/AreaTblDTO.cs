using System.ComponentModel.DataAnnotations;

namespace EcommerceProjectDotNetCore.Model
{
    public class AreaTblDTO
    {
        // 1.Start :- ________________________________________________AreaId
        public int AreaId { get; set; }
        // 1.End :- AreaId

        // 2.Start :- ________________________________________________CountryId (Foreign Key)
        [Required(ErrorMessage = "Please Select Country")]
        public int CountryId { get; set; }
        // 2.End :- CountryId (Foreign Key)

        // 3.Start :- ________________________________________________StateId (Foreign Key)
        [Required(ErrorMessage = "Please Select State")]
        public int StateId { get; set; }
        // 3.End :- StateId (Foreign Key)

        // 4.Start :- ________________________________________________CityId (Foreign Key)
        [Required(ErrorMessage = "Please Select City")]
        public int CityId { get; set; }
        // 4.End :- CityId (Foreign Key)

        // 5.Start :- ________________________________________________Area Name
        [Required(ErrorMessage = "Please Enter Area Name")]
        [RegularExpression(@"^[A-Za-z\s]{1,50}$", ErrorMessage = "Please Enter Area Name Alphabetic 1 to 50 size")]
        public string? AreaName { get; set; }
        // 5.End :- Area Name

        // 6.Start :- ________________________________________________Pincode
        [Required(ErrorMessage = "Please Enter Pincode")]
        [RegularExpression(@"^\d{4,10}$", ErrorMessage = "Please Enter Valid Pincode (4 to 10 digits only)")]
        public string? Pincode { get; set; }
        // 6.End :- Pincode

        // 7.Start :- ________________________________________________Status
        [Required(ErrorMessage = "Please Enter Status")]
        public string? Status { get; set; }
        // 7.End :- Status

        // 8. ________________________________________________________________Start Entry date
        public DateTime EntryDate { get; set; }
        // 8. Start Entry date
    }
}
