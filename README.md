# GymManagementSystemGroup03

ASP.NET Core MVC (net8.0) + EF Core (SQL Server). Session 2 built the entities, the relationships, the configurations and the DbContext; Session 3 adds the repository pattern, dependency injection and the Plan edit page.

## Session 3 changes

### 1. Repository pattern
- `Repositories/Interfaces/IPlanRepository.cs` - `GetAllAsync` and `GetPlanByIdAsync`
- `Repositories/Classes/PlanRepository.cs` - the implementation, using `GymDbContext`
- `Repositories/Interfaces/IMembershipRepository.cs` - empty, created in the session for the next step
- `Repositories/Classes/FakeRepos.cs` - empty, used in the session to show that the controller can be swapped to another implementation
- `Controllers/PlanController.cs` - no longer creates a `DbContext` itself; it asks for `IPlanRepository`

### 2. Dependency injection
- `Program.cs` registers `AddScoped<IPlanRepository, PlanRepository>()` and `AddDbContext<GymDbContext>(...)`
- `appsettings.json` holds the connection string under `ConnectionStrings:DefaultConnection`
- `GymDbContext` now takes `DbContextOptions<GymDbContext>` in its constructor; the hardcoded `OnConfiguring` is gone

### 3. Plan edit (GET)
- `PlanController.Edit(int id, CancellationToken)` - `id <= 0` -> `NotFound()`, a missing or inactive plan -> back to the index, otherwise the plan is passed to the view
- `Views/Plans/Edit.cshtml` - the edit form (name read-only, price, duration, description)

### 4. Views
- `Views/Shared/_Layout.cshtml` - the sidebar, top bar, current page name and today's date
- `Views/_ViewImports.cshtml` - the `@using`s and the tag helpers
- `Views/Plans/Index.cshtml` - one card per plan, the active/inactive badge, the empty state, and the Edit / Deactivate / Activate buttons
- `wwwroot/assets/` - the frontend template's CSS, icons and `site.js`

## Not taken from the video

The session videos were read frame by frame. These pieces were not visible on screen, so they are written to fit the rest of the code - review them before you rely on them:

- the end of the connection string in `appsettings.json` (the editor cut it off at `TrustServerCertif`); completed to `TrustServerCertificate=True`
- `GetPlanByIdAsync` in the interface and in `PlanRepository` (only the call is shown)
- `PlanRepository` taking `GymDbContext` in its constructor (the video shows `new GymDbContext()` before the DI step)
- the tail of the `Edit` action (`return RedirectToAction(nameof(Index))` and `return View(plan)`)
- the two card buttons in `Views/Plans/Index.cshtml` (Edit link and the active/inactive form), taken from the frontend template's `plans.html`
- `Views/Plans/Edit.cshtml`, taken from the frontend template's `PLanEdit.html`
- `PlanConfiguration` for Name, Description and Price (the mentor's Session 2 feedback, not the Session 3 video)

The Deactivate / Activate buttons post back to `#` because the session only writes the Edit GET action; the POST side comes later in the course.

## Run it

```powershell
Add-Migration "Initial Create"
Update-Database
```

Then open `/Plan` for the plans page and `/Plan/Edit/1` for the edit page.
