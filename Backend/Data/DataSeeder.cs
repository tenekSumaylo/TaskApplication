using Microsoft.EntityFrameworkCore;

namespace TaskApp.Data
{
    public static class DataSeeder
    {
        public static void EnsurePopulated( this IApplicationBuilder app )
        {
            TaskApplicationContext? context = app.ApplicationServices.CreateScope().ServiceProvider
                .GetService<TaskApplicationContext>();

            if ( context is null )
            {
                return;
            }

            if ( context.Database.GetPendingMigrations().Any() )
            {
                context.Database.Migrate();
            }

            if ( !context.Tasks.Any())
            {

            }
            context.SaveChanges();
        }
    }
}
