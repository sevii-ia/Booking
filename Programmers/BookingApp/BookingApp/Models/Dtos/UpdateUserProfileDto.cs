using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    public class UpdateUserProfileDto
    {
        [Required(ErrorMessage = "Вкажіть тип власника")]
        public string OwnerType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть прізвище")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Вкажіть дату народження")]
        [DataType(DataType.Date)]
        public DateTime Birthday { get; set; }
    }

}
