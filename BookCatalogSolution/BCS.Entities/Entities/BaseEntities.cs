using System.ComponentModel.DataAnnotations;

namespace BCS.Entities.Entities;

public class BaseEntities
{
    [Key]
    public int  Id { get; set; } //PK

    //Audit Fields
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdateAt { get; set; }
    public DateTime? DeleteAt { get; set; }

    //User table PK reference
    public int? CreatedByUserId { get; set; }
    public int? UpdatedByUserId { get; set; }
    public int? DeletedByUserId { get; set; }
}
