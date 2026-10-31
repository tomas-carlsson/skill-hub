using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using SkillHub.Application;
using SkillHub.Infrastructure;
using SkillHub.Presentation.Navigation;
using System;


namespace SkillHub.Presentation
{

    public partial class App : Microsoft.UI.Xaml.Application
    {
        private Window? _window;
        public static IServiceProvider serviceProvider { get; private set; } = null!;

        public App()
        {
            InitializeComponent();

            var services = new ServiceCollection();

            services.ApplicationRegisterAll();
            services.InfrastructureRegistrationAll();

            services.AddSingleton<INavigationService, NavigationService>();

            services.AddTransient<MainWindow>();


            serviceProvider = services.BuildServiceProvider();

            
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            _window = serviceProvider.GetRequiredService<MainWindow>();
            _window.Activate();
        }
    }
}
