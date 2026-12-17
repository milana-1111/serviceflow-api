namespace ServiceFlow.Api.Models;

public class Service
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }

    public List<Appointment> Appointments { get; set; } = new();
}