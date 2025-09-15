using System.ComponentModel.DataAnnotations;

namespace BookingApp.Models.Dtos
{
    
    public class UpdateHostDto
    {
        [Required(ErrorMessage = "Будь ласка, оберіть тип власника")]
        public string OwnerType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Прізвище обов'язкове")]
        [StringLength(50, ErrorMessage = "Прізвище не може перевищувати 50 символів")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Будь ласка, вкажіть дату народження")]
        [DataType(DataType.Date)]
        [Display(Name = "Дата народження")]
        public DateTime? Birthday { get; set; } = new DateTime(2000, 1, 1);
    }
}
