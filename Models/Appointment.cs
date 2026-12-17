namespace ServiceFlow.Api.Models;

public class Appointment
{
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public string Status { get; set; } = "Planned";

    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public int MasterId { get; set; }
    public Master Master { get; set; } = null!;
}