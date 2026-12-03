## EntityFramework Core sample for the Parbad storage

This sample keeps Parbad's tables in the application's own database: `ShopDbContext` adds Parbad's entities with
`modelBuilder.UseParbad()`, and Parbad uses it with `UseEfCore<ShopDbContext>()` (see `Program.cs`).

**Before running the application**:

* Set the connection string `Shop` in `appsettings.json`. By default it uses SQL Server LocalDB.
* Create the database:
```
dotnet ef database update --context ShopDbContext
```

The migrations are already included. After changing the model (yours or the table options of Parbad), add a migration:
```
dotnet ef migrations add "Your Migration Name" --context ShopDbContext
```

Learn more about the EF Core storage: [Storage](https://sina-soltani.github.io/Parbad/docs/storage)
