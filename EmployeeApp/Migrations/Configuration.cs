namespace EmployeeApp.Migrations
{
    using System.Data.Entity.Migrations;

    internal sealed class Configuration : DbMigrationsConfiguration<EmployeeApp.Data.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(EmployeeApp.Data.AppDbContext context)
        {
            context.Departments.AddOrUpdate(
                d => d.Name,
                new Models.Department { Name = "Recursos Humanos" },
                new Models.Department { Name = "Tecnología" },
                new Models.Department { Name = "Finanzas" },
                new Models.Department { Name = "Marketing" },
                new Models.Department { Name = "Ventas" }
            );

            context.SaveChanges();
        }
    }
}
