using System.ComponentModel.DataAnnotations;

namespace BCS.Entities.Entities;

public class Book : BaseEntities
{
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(50)]
    public string Author { get; set; } = string.Empty;

    public int PublishedYear { get; set; }

    public decimal Price { get; set; }
}
