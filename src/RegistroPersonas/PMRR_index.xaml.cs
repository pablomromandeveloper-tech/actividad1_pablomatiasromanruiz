using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Xamarin.Forms;

namespace RegistroPersonas
{
    public partial class PMRR_index : ContentPage
    {
        private readonly ArchivoRegistros archivo;
        private readonly ObservableCollection<Registro> registros = new ObservableCollection<Registro>();
        private bool? compacto;

        public Command PasarAEdad { get; }
        public Command PasarACelular { get; }

        public PMRR_index(ArchivoRegistros archivo)
        {
            this.archivo = archivo;
            InitializeComponent();
            PasarAEdad = new Command(() => Edad.Focus());
            PasarACelular = new Command(() => Celular.Focus());
            BindingContext = this;
            Estado.ItemsSource = (IList)Validacion.Estados;
            BindableLayout.SetItemsSource(Filas, registros);

            try
            {
                foreach (var registro in archivo.Cargar())
                    registros.Add(registro);
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException || e is InvalidOperationException)
            {
                MostrarMensaje("No se pudo leer la lista local. No se sobrescribirá el archivo.", true);
                Guardar.IsEnabled = false;
            }
            ActualizarTotal();
        }

        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);
            if (width <= 0)
                return;

            bool pasaAUnaColumna = width < 580;
            int margen = pasaAUnaColumna ? 16 : 30;
            bool windows = Device.RuntimePlatform == Device.WPF;
            int margenDerecho = margen + (windows ? 17 : 0);
            bool hayDesplazamiento = width < Tabla.WidthRequest + margen + margenDerecho + (windows ? 10 : 0);
            AyudaTabla.IsVisible = hayDesplazamiento;
            DesplazamientoTabla.HorizontalScrollBarVisibility =
                hayDesplazamiento ? ScrollBarVisibility.Always : ScrollBarVisibility.Never;
            Tabla.Padding = new Thickness(0, 0, 0, windows && hayDesplazamiento ? 17 : 0);
            if (compacto == pasaAUnaColumna)
                return;

            compacto = pasaAUnaColumna;
            Contenido.Padding = new Thickness(margen, 25, margenDerecho, 24);
            Colocar(BloqueNombres, 0, 0, pasaAUnaColumna ? 2 : 1);
            Colocar(BloqueEdad, pasaAUnaColumna ? 1 : 0, pasaAUnaColumna ? 0 : 1, pasaAUnaColumna ? 2 : 1);
            Colocar(BloqueCelular, pasaAUnaColumna ? 2 : 1, 0, pasaAUnaColumna ? 2 : 1);
            Colocar(BloqueEstado, pasaAUnaColumna ? 3 : 1, pasaAUnaColumna ? 0 : 1, pasaAUnaColumna ? 2 : 1);
            Colocar(BloqueEmail, pasaAUnaColumna ? 4 : 2, 0, 2);
            Guardar.HorizontalOptions = pasaAUnaColumna ? LayoutOptions.Fill : LayoutOptions.Start;
        }

        private static void Colocar(View control, int fila, int columna, int ancho)
        {
            Grid.SetColumnSpan(control, 1);
            Grid.SetColumn(control, columna);
            Grid.SetColumnSpan(control, ancho);
            Grid.SetRow(control, fila);
        }

        private void Guardar_Clicked(object sender, EventArgs e)
        {
            var campo = Validacion.Revisar(Nombres.Text, Edad.Text, Celular.Text, Estado.SelectedItem as string,
                                           Email.Text, out var registro, out var mensaje);
            if (campo != Campo.Ninguno)
            {
                MostrarMensaje(mensaje, true);
                switch (campo)
                {
                    case Campo.Nombres: Nombres.Focus(); break;
                    case Campo.Edad: Edad.Focus(); break;
                    case Campo.Celular: Celular.Focus(); break;
                    case Campo.Estado: Estado.Focus(); break;
                    case Campo.Email: Email.Focus(); break;
                }
                return;
            }

            try
            {
                var copia = registros.ToList();
                copia.Add(registro);
                archivo.Guardar(copia);
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is InvalidOperationException)
            {
                MostrarMensaje("No se pudo guardar. Tus datos siguen en el formulario; inténtalo otra vez.", true);
                return;
            }

            registros.Add(registro);
            ActualizarTotal();
            Nombres.Text = Edad.Text = Celular.Text = Email.Text = "";
            Estado.SelectedIndex = -1;
            Guardar.Focus();
            MostrarMensaje("Registro guardado. Grupo: " + registro.GrupoEdad + ".", false);
        }

        private void ActualizarTotal()
        {
            Total.Text = $"Total: {registros.Count} {(registros.Count == 1 ? "registro" : "registros")}";
            Vacio.IsVisible = registros.Count == 0;
            Filas.IsVisible = registros.Count > 0;
        }

        private void MostrarMensaje(string texto, bool error)
        {
            Mensaje.Text = texto;
            Mensaje.TextColor = Color.FromHex(error ? "#9E2F24" : "#07564F");
            Mensaje.IsVisible = true;
        }
    }
}
