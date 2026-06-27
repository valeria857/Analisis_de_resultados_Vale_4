using Microsoft.Extensions.DependencyInjection;

namespace Analisis_de_resultados_Vale_4
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new BanderaPage());       }
    }
}