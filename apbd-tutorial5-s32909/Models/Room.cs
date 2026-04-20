namespace apbd_tutorial5_s32909.Models;

public class Room
{
    public int Id { get; set; }
    public String Name { get; set; } = "";
    public String BuildingCode { get; set; } = "";
    public int Floor { get; set; }
    public int Capacity { get; set; }
    public bool HasProjector { get; set; }
    public bool IsActive { get; set; }
}