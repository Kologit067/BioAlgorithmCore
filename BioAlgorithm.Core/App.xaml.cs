using System.Windows;
using BioAlgorithm.Data.Contract.HittingSet.Data.Contract.Interfaces;
using BioAlgorithm.Dapper.Data.HittingSet.Data;
using BioAlgorithm.Services.Contract;
using BioAlgorithm.Services.HittingSet;
using BioAlgorithmViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace BioAlgorithm.Core
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly ServiceProvider serviceProvider;

        public App()
        {
            ServiceCollection services = new();
            services.AddSingleton<IHittingSetRepository, HittingSetRepository>();
            services.AddSingleton<IHittingSetService, HittingSetService>();
            services.AddTransient<AlgorithmViewModel>();
            services.AddTransient<BioAlgorithm.BioAlgorithmView>();
            serviceProvider = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            serviceProvider.GetRequiredService<BioAlgorithm.BioAlgorithmView>().Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            serviceProvider.Dispose();
            base.OnExit(e);
        }
    }

}
