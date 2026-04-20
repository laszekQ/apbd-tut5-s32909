using System.ComponentModel.DataAnnotations;

namespace apbd_tutorial5_s32909.Models;

public class Room
{
    public int Id { get; set; }
    
    [Required(AllowEmptyStrings = false)]
    public String Name { get; set; } = "";
    
    [Required(AllowEmptyStrings = false)]
    public int BuildingCode { get; set; }
    public int Floor { get; set; }
    
    [Range(1, int.MaxValue)]
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
}