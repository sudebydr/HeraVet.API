namespace HeraVet.API.Core.DTOs.Admin;

public class DashboardStatsDto
{
  public int TotalUsers { get; set; }
  public int TotalDoctors  { get; set; }
  public int TotalPets { get; set; }
  public int TotalAppointments { get; set; }
  public int PendingAppointments { get; set; }
  
}
