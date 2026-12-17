namespace ServiceFlow.Api.Models;

public class Master
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;

    public List<Appointment> Appointments { get; set; } = new();
}