# Platform Demo 024

This repository contains a .NET 8 solution created as part of a technical assessment for Logicim Tech.

## Task Description

- Share a link to a new GitHub repository with recruiting@logicimtech.com.
- The GitHub repository name is: `platform_demo_024`.
- The repository contains a single .NET solution and a README.md file.

### .NET Solution: PlatformDemo

The solution contains **2 projects**:

#### 1. .NET 8 Class Library (PlatformDemo.Data)

- Contains **Entity Framework DbContext** using LocalDB
- Includes:
  - `ServicePlan` class (Id, Date of purchase)
  - `Timesheet` class (Id, related service plan, StartDateTime, EndDateTime, Description)
- A service plan can have **0 or more timesheets**

#### 2. ASP.NET Core 8 Web App (PlatformDemo.Web)

- References the class library
- Builds a page showing the list of service plans along with:
  - Date of purchase
  - Number of timesheets
- Each service plan shows on **a single line**, even if it has no timesheets
- Seeds sample data (10–15 service plans, 0–5 timesheets per service plan)

### Additional Instructions

- Code is documented with **proper comments**
- Project includes **personal enhancements** to show capabilities (visual or functional)
- If something was unspecified, judgment was applied and explained in code comments
