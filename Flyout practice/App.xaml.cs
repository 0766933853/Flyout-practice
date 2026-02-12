using Microsoft.Extensions.DependencyInjection;

namespace Flyout_practice
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        
            MainPage = new MainPage();

        }
    }
}