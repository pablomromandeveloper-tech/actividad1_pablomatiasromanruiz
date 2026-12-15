using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Xamarin.Forms.Platform.WPF;

namespace RegistroPersonas.Windows
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            var escritorio = new Application();
            escritorio.DispatcherUnhandledException += (sender, error) =>
            {
                MessageBox.Show(error.Exception.ToString(), "Registro de personas", MessageBoxButton.OK, MessageBoxImage.Error);
                error.Handled = true;
                escritorio.Shutdown(1);
            };
            Xamarin.Forms.Forms.Init();
            ConfigurarFoco(escritorio);

            var ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                    "Actividad1.RegistroPersonas", "registros.xml");
            var ventana = new Ventana(ruta);
            escritorio.Run(ventana);
        }

        internal static void ConfigurarFoco(Application escritorio)
        {
            var tono = new SolidColorBrush(Color.FromRgb(7, 86, 79));
            escritorio.Resources["DefaultTitleBarBackgroundColor"] = tono;
            var tipo = typeof(FormsTextBox);
            var estilo = new Style(tipo, (Style)escritorio.FindResource(tipo));
            var enfocado = new Trigger { Property = UIElement.IsKeyboardFocusWithinProperty, Value = true };
            enfocado.Setters.Add(new Setter(Control.BorderBrushProperty, tono));
            enfocado.Setters.Add(new Setter(Control.BorderThicknessProperty, new Thickness(2)));
            estilo.Triggers.Add(enfocado);
            escritorio.Resources[tipo] = estilo;
        }
    }

    internal sealed class Ventana : FormsApplicationPage
    {
        public Ventana(string ruta)
        {
            Title = "Registro de personas — Xamarin.Forms";
            Width = 1000;
            Height = 840;
            MinWidth = 350;
            MinHeight = 440;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            Background = new SolidColorBrush(Color.FromRgb(244, 247, 247));
            LoadApplication(new RegistroPersonas.App(ruta));
        }
    }
}
