namespace apbd_tutorial5_s32909.Models;

public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public String OrganizerName { get; set; } = "";
    public String Topic { get; set; } = "";
    public DateOnly Date { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public String Status { get; set; } = "";
}