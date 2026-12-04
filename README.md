# Plan Master

ASP.NET MVC 5 loan plan and EMI schedule app, implemented with C# and ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataReader`). It does not use Entity Framework.

## Open and run

1. Open `PlanMaster.sln` in Visual Studio 2022 with the ASP.NET and web development workload and the .NET Framework 4.8 developer pack.
2. Restore the four NuGet packages listed in `PlanMaster/packages.config`.
3. Run `Database/PlanMasterDb.sql` against a local SQL Server LocalDB instance.
4. Set `PlanMaster` as the startup project and start with IIS Express.

The app saves loan plans using ADO.NET and SQL stored procedures, calculates the reducing-balance EMI, and generates one dated installment for each tenure month. The default connection targets `(localdb)\MSSQLLocalDB`.
