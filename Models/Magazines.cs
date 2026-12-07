using System.ComponentModel.DataAnnotations;

namespace HanesKMVCApp.Models
{
    public class Magazines
    {
        public int ID { get; set; }

        [Required(ErrorMessage = "Meow! Title is required")]
        [Display(Name = "Magazine Title")]
        [StringLength(30, ErrorMessage = "Meow! Something's not right here. Please enter the title using 30 characters or less.")]
        [RegularExpression("^[a-zA-Z ]*$", ErrorMessage = "Meow! Only alphabetic letters and spaces are allowed.")]
        public string? Title { get; set; }
    }
}
