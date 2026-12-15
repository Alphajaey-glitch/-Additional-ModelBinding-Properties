using ModelValidationsExample.CustomModelBinders;

namespace ModelValidationsExample
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllers(options =>
            {
                //options.ModelBinderProviders.Insert(0, new PersonBinderProvider());
            }).AddXmlSerializerFormatters();

            var app = builder.Build();


            app.UseStaticFiles();
            app.UseRouting();
            app.MapControllers();
            

            app.Run();
        }
    }
}
