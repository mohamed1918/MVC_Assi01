namespace MVC_Assi01
{
    public class Program
    {
        
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            //var app = builder.Build();

            //app.MapGet("/", () => "Hello World!");

            //app.Run();

            builder.Services.AddControllersWithViews(); // for MVC

            #region test code
            var app = builder.Build();
            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseRouting();

            app.MapGet("/", async context =>
            {         
                await context.Response.WriteAsync("Hello World!");
            });

            app.MapGet("/mohamed", async context =>
            {
                await context.Response.WriteAsync("Hello mohammed!");
            });

            app.Run();

            #endregion
        }
    }
}
