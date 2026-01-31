using System.ComponentModel.DataAnnotations;
using BCS.Web.Validations;
namespace BCS.Web.ViewModels
{
    public class BookViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters")]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author Name is required")]
        [StringLength(50, ErrorMessage = "Author Name cannot be longer than 50 characters")]
        public string Author { get; set; }

        [Required(ErrorMessage = "Published Year is required")]
        [CurrentYearRange(1900)]
        [Display(Name = "Published Year")]
        public int PublishedYear { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
    }
}
