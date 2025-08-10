using GraphQLDemo.API.DataLoaders;
using GraphQLDemo.API.Schema.Mutations;
using GraphQLDemo.API.Schema.Queries;
using GraphQLDemo.API.Schema.Subscriptions;
using GraphQLDemo.API.Services;
using GraphQLDemo.API.Services.Courses;
using GraphQLDemo.API.Services.Instructors;
using Microsoft.EntityFrameworkCore;

namespace GraphQLDemo.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddGraphQLServer()
                .AddQueryType<Query>()
                .AddMutationType<Mutation>()
                .AddSubscriptionType<Subscription>()
                .AddInMemorySubscriptions();

            builder.Services.AddPooledDbContextFactory<SchoolDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("default")));
            builder.Services.AddScoped<CoursesRepository>();
            builder.Services.AddScoped<InstructorsRepository>();
            builder.Services.AddScoped<InstructorDataLoader>();

            var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");
            app.UseRouting();

            app.UseWebSockets();

            app.UseEndpoints(endpoints => { endpoints.MapGraphQL(); });

            app.ApplyMigrations();

            app.Run();
        }
    }

    public static class MigrationExtensions
    {
        public static WebApplication ApplyMigrations(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                IDbContextFactory<SchoolDbContext> contextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<SchoolDbContext>>();
                
                using(SchoolDbContext context = contextFactory.CreateDbContext())
                {
                    context.Database.Migrate();
                }
            }
            return app;
        }
    }
}
