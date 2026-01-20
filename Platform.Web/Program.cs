using Microsoft.EntityFrameworkCore;
using PlatformDemo.Data; // make sure this matches your class library namespace

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Add EF Core DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ✅ Seed the database after building the app
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Create the database if it doesn't exist
    context.Database.EnsureCreated();

    // Seed data if no service plans exist
    if (!context.ServicePlans.Any())
    {
        for (int i = 1; i <= 12; i++)
        {
            var plan = new ServicePlan
            {
                DateOfPurchase = DateTime.Now.AddDays(-i * 10)
            };

            var random = new Random();
            int timesheetCount = random.Next(0, 6); // 0-5 timesheets per plan

            for (int j = 0; j < timesheetCount; j++)
            {
                plan.Timesheets.Add(new Timesheet
                {
                    StartDateTime = DateTime.Now.AddHours(-j * 2),
                    EndDateTime = DateTime.Now.AddHours(-j),
                    Description = $"Timesheet {j + 1}"
                });
            }

            context.ServicePlans.Add(plan);
        }

        context.SaveChanges();
    }
}

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Map default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
