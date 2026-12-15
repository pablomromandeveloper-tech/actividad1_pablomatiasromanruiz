using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace RegistroPersonas
{
    public sealed class Registro
    {
        public string Nombres { get; set; }
        public int Edad { get; set; }
        public string Celular { get; set; }
        public string Estado { get; set; }
        public string Email { get; set; }

        public string GrupoEdad => Edad < 18 ? "Menor de edad"
                                  : Edad < 65 ? "Mayor de edad"
                                  : "Tercera edad";
    }

    public enum Campo { Ninguno, Nombres, Edad, Celular, Estado, Email }

    public static class Validacion
    {
        public static readonly System.Collections.Generic.IReadOnlyList<string> Estados =
            Array.AsReadOnly(new[] { "Soltero/a", "Casado/a", "Unión libre", "Divorciado/a", "Viudo/a" });

        public static Campo Revisar(string nombres, string edad, string celular, string estado,
                                    string email, out Registro registro, out string mensaje)
        {
            registro = null;
            nombres = Regex.Replace((nombres ?? "").Trim(), @"\s+", " ");
            if (nombres.Length > 100 || nombres.Split(' ').Count(p => p.Any(char.IsLetter)) < 2)
            {
                mensaje = "Escribe al menos un nombre y un apellido (máximo 100 caracteres).";
                return Campo.Nombres;
            }

            if (!int.TryParse((edad ?? "").Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int anios)
                || anios > 120)
            {
                mensaje = "Escribe una edad entera entre 0 y 120 años.";
                return Campo.Edad;
            }

            celular = (celular ?? "").Trim();
            if (celular.Length > 24 || !Regex.IsMatch(celular, @"^\+?[0-9 ()-]+$")
                || celular.Count(c => c >= '0' && c <= '9') < 7
                || celular.Count(c => c >= '0' && c <= '9') > 15)
            {
                mensaje = "Escribe un celular de 7 a 15 dígitos. Puedes incluir el prefijo +.";
                return Campo.Celular;
            }

            if (!Estados.Contains(estado))
            {
                mensaje = "Selecciona un estado civil de la lista.";
                return Campo.Estado;
            }

            email = (email ?? "").Trim();
            if (email.Length > 254 || !Regex.IsMatch(email,
                @"^[^@\s<>.,;:""]+(?:\.[^@\s<>.,;:""]+)*@[A-Za-z0-9-]+(?:\.[A-Za-z0-9-]+)*\.[A-Za-z]{2,63}$"))
            {
                mensaje = "Escribe un correo válido, por ejemplo: nombre@ejemplo.com.";
                return Campo.Email;
            }

            registro = new Registro { Nombres = nombres, Edad = anios, Celular = celular, Estado = estado, Email = email };
            mensaje = "";
            return Campo.Ninguno;
        }
    }
}
