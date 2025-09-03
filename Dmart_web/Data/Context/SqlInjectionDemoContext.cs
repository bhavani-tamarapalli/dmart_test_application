using Dmart_web.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Dmart_web.Data.Context
{
    public class SqlInjectionDemoContext:DbContext
    {
        public SqlInjectionDemoContext(DbContextOptions<SqlInjectionDemoContext> options)
            : base(options)
        {
        }
        public DbSet<UserDemo> UserDemo { get; set; }

    }
}
