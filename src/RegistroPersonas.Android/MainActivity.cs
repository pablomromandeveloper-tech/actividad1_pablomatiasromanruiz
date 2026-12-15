using System.IO;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Xamarin.Forms.Platform.Android;

namespace RegistroPersonas.AndroidHost
{
    [Activity(Label = "Registro de personas", Theme = "@style/RegistroTema", MainLauncher = true,
              Exported = true, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation |
              ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
    public sealed class MainActivity : FormsAppCompatActivity
    {
        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            Window.SetSoftInputMode(SoftInput.AdjustResize);
            Xamarin.Forms.Forms.Init(this, savedInstanceState);
            LoadApplication(new RegistroPersonas.App(Path.Combine(FilesDir.AbsolutePath, "registros.xml")));
        }
    }
}
