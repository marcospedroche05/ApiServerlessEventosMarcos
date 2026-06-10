using ApiServerlessEventosMarcos.Data;
using ApiServerlessEventosMarcos.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ApiServerlessEventosMarcos
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddCors(p => p.AddPolicy("corsenabled", options =>
            {
                options.WithOrigins("*").AllowAnyMethod().AllowAnyHeader();
            }));

            services.AddControllers();

            services.AddTransient<RepositoryEventos>();

            string connectionString = Configuration.GetConnectionString("SqlServer");
            services.AddDbContext<EventosContext>(options =>
                options.UseSqlServer(connectionString));
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseCors("corsenabled");
            app.UseAuthorization();
            app.UseEndpoints(endpoints => endpoints.MapControllers());
        }
    }
}