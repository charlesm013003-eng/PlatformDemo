using Microsoft.AspNetCore.Mvc;
using PlatformDemo.Data;

public class ServicePlansController : Controller
{
    private readonly ApplicationDbContext _context;

    public ServicePlansController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var plans = _context.ServicePlans
            .Select(p => new ServicePlanViewModel
            {
                Id = p.Id,
                DateOfPurchase = p.DateOfPurchase,
                TimesheetCount = p.Timesheets.Count
            })
            .ToList();

        return View(plans);
    }
}
