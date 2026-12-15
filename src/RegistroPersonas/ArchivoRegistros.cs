using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace RegistroPersonas
{
    public sealed class ArchivoRegistros
    {
        private readonly string ruta;
        private readonly XmlSerializer serializador = new XmlSerializer(typeof(List<Registro>));

        public ArchivoRegistros(string ruta)
        {
            this.ruta = ruta;
        }

        public List<Registro> Cargar()
        {
            try
            {
                using (var archivo = File.OpenRead(ruta))
                    return (List<Registro>)serializador.Deserialize(archivo);
            }
            catch (FileNotFoundException) { return new List<Registro>(); }
            catch (DirectoryNotFoundException) { return new List<Registro>(); }
        }

        public void Guardar(List<Registro> registros)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ruta));
            var temporal = ruta + ".tmp";
            try
            {
                using (var archivo = File.Create(temporal))
                    serializador.Serialize(archivo, registros);
                if (File.Exists(ruta))
                    File.Replace(temporal, ruta, null);
                else
                    File.Move(temporal, ruta);
            }
            finally
            {
                if (File.Exists(temporal))
                    File.Delete(temporal);
            }
        }
    }
}
