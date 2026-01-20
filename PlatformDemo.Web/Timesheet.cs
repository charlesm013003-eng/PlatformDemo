public class Timesheet
{
    public int Id { get; set; }

    public int ServicePlanId { get; set; }
    public ServicePlan ServicePlan { get; set; } = null!;

    public DateTime StartDateTime { get; set; }
    public DateTime EndDateTime { get; set; }

    public string Description { get; set; } = string.Empty;
}
