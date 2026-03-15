# BloodBankManagementSystem (Full)

This is a full ASP.NET Core MVC (.NET 8) project skeleton with Identity and role-based registration (Donor/Recipient).

## Quick start

1. Open the folder in Visual Studio or VS Code.
2. Restore packages: `dotnet restore`
3. Install EF tool if you haven't: `dotnet tool install --global dotnet-ef`
4. Create migration and update DB:
   `dotnet ef migrations add InitialCreate`
   `dotnet ef database update`
5. Run: `dotnet run`
6. Login as seeded admin:
   Email: admin@bloodbank.local
   Password: Admin@12345

## Notes
- Connection string uses LocalDB `(localdb)\\mssqllocaldb` by default.
- If you prefer SQLite, change `ApplicationDbContext` provider and `appsettings.json`.
