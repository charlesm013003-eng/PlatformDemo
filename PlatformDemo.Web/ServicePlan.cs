public class ServicePlan
{
    public int Id { get; set; }
    public DateTime DateOfPurchase { get; set; }

    // A service plan can have zero or more timesheets
    public ICollection <Timesheet> Timesheets { get; set; } = new List<Timesheet>();
}
