using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using FinanzasPersonales.Web.Models;

namespace FinanzasPersonales.Web.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<FinanzasPersonales.Web.Models.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(AppDbContext context)
        {
            var cats = new List<Category>
            {
                new Category { Name = "Salario",  IsIncome = true  },
                new Category { Name = "Ventas",   IsIncome = true  },
                new Category { Name = "Comida",   IsIncome = false },
                new Category { Name = "Transporte", IsIncome = false },
                new Category { Name = "Servicios",  IsIncome = false }
            };

            foreach (var c in cats)
                if (!context.Categories.Any(x => x.Name == c.Name))
                    context.Categories.Add(c);
        }
    }
}
