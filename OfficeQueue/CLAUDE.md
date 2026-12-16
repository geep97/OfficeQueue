# OfficeQueue

ASP.NET Core MVC on .NET 10, EF Core, SQL Server, ASP.NET Identity.
Students queue or book slots to see lecturers during office hours.

## Who does what
I write all the C#. You write only the views and styling.

- You may edit: `Views/**`, `wwwroot/css/**`, and `wwwroot/js/**` when asked.
- Never edit: `Controllers`, `Services`, `DTOs`, `Models`, `ViewModels`, `Data`,
  `Migrations`, `Program.cs`, `appsettings*.json` or the `.csproj`.
- If a view needs a C# change, stop and tell me what and why. Don't make it.
- Never run migration or database commands, and never commit or push.

## View rules
- Use the Bootstrap already in `wwwroot/lib`. No CDN links or new packages.
- Put custom styles in `wwwroot/css/site.css`. No inline styles.
- Use tag helpers (`asp-for`, `asp-action`), not hand-written URLs.
- No business logic or database access in views. Only show what the model gives.
- Anything that changes data is a POST form, never a link.
- Never use `Html.Raw` on user data.
- Design for phones first. Most students will use one.
- Every input has a label, focus is visible, and colour is never the only signal.
- Plain, calm and readable. Short wording. No filler text or invented data.

## How to do a task
1. Read the controller, its view models, `_ViewImports` and `_Layout` first.
2. Do only what "Current task" says.
3. Run `dotnet build` and fix any errors in the views.
4. List the files you changed, and any C# you think I should change.

## Current task: sign-in and role home pages

1. `Views/Account/Login.cshtml`
   - Model is `LoginViewModel`. POSTs to `Login`, with `ReturnUrl` as a hidden field.
   - Field errors beside each field. General error (ModelOnly validation summary)
     above the form with `role="alert"`.
   - `autocomplete="username"` and `autocomplete="current-password"`.
   - Include `_ValidationScriptsPartial` in the Scripts section.
   - No register or forgot-password links. Those don't exist.
2. `Views/Account/AccessDenied.cshtml`
   - Say they don't have access, with a link to Home/Index.
3. `Views/Student/Index.cshtml`, `Views/Lecturer/Index.cshtml`, `Views/Admin/Index.cshtml`
   - No model. Just a heading and "Signed in as" with `User.Identity.Name`.
   - No placeholder cards or fake numbers. Real content comes later.
4. `Views/Shared/_LoginPartial.cshtml`
   - Signed in: the user name and a Sign out button that POSTs to Account/Logout.
   - Signed out: show nothing.
5. `Views/Shared/_Layout.cshtml`
   - Add `_LoginPartial` to the navbar, working in the mobile menu too.
   - Remove both Privacy links. App name is "Office Queue".
6. Delete `Views/Home/Index.cshtml` and `Views/Home/Privacy.cshtml` if they exist.