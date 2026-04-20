using System.ComponentModel.DataAnnotations;

namespace apbd_tutorial5_s32909.Models;

public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    public String OrganizerName { get; set; } = "";
    
    [Required(AllowEmptyStrings = false)]
    public String Topic { get; set; } = "";
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public String Status { get; set; } = "";
    
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndTime <= StartTime)
            yield return new ValidationResult("EndTime must be later than StartTime.", new[] { nameof(EndTime) });
    }
}