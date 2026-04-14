using DataAccess.Extensions;
using Domain.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Presentation
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using IHost host = Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddDataAccess(context.Configuration);
                services.AddScoped<CustomerService>();
                services.AddTransient<Form2>();
            })
            .Build();

            var mainForm = host.Services.GetRequiredService<Form2>();
            Application.Run(mainForm);
        }
    }
}
