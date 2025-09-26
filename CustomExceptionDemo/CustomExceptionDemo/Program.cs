using CustomExceptionDemo.Common;

namespace CustomExceptionDemo
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            

            app.UseMiddleware<CustomExceptionMiddleware>();
            //try
            //{

            //    int i = 0;
            //    int j = 10;
            //    int result = j / i; // This will cause a DivideByZeroException

            //}   
            //catch (Exception ex)
            //{
            //    var logger = app.Services.GetRequiredService<ILogger<Program>>();
            //    logger.LogError(ex, "An error occurred during application startup.");
            //}
            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
