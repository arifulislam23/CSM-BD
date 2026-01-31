using System.ComponentModel.DataAnnotations;

namespace BCS.Web.Validations;

public class CurrentYearRangeAttribute : RangeAttribute
{
    public CurrentYearRangeAttribute(int minimum)
        : base(minimum, DateTime.Now.Year)
    {
        ErrorMessage = $"Please enter a valid year between {minimum} and {DateTime.Now.Year}";
    }
}
