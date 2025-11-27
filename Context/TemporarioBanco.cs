using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ParquimetroDsin.Context;

namespace ParquimetroDsin
{
    public class TemporarioBanco : IDesignTimeDbContextFactory<BaseContext>
    {
        public BaseContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<BaseContext>();

            optionsBuilder.UseMySql(
                "Server=localhost;Database=parquimetro_dsin;User=root;Password=;",
                new MySqlServerVersion(new Version(8, 0, 36))
            );

            return new BaseContext(optionsBuilder.Options);
        }
    }
}