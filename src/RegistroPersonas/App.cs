using Xamarin.Forms;
using Xamarin.Forms.Xaml;

[assembly: XamlCompilation(XamlCompilationOptions.Compile)]

namespace RegistroPersonas
{
    public sealed class App : Application
    {
        public App(string archivo)
        {
            MainPage = new PMRR_index(new ArchivoRegistros(archivo));
        }
    }
}
