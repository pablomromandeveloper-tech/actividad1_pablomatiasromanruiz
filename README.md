# Actividad 1 · Registro de personas

**Pablo Matias Roman Ruiz**

Aplicación escrita en C# y XAML con **Xamarin.Forms 5.0.0.2662**. El formulario registra nombre y apellido, edad, celular, estado civil y correo electrónico. La tabla muestra **Nombres · Edad · Celular · Estado · E-mail · Grupos Edad** y actualiza el total después de cada guardado.

| Edad | Clasificación |
| --- | --- |
| 0 a 17 | Menor de edad |
| 18 a 64 | Mayor de edad |
| 65 a 120 | Tercera edad |

No se aceptan edades negativas, fraccionarias, vacías ni superiores a 120. El archivo `registros.xml` se guarda en el almacenamiento local de la aplicación, por lo que la lista se conserva al cerrar y volver a abrir. No se requiere una cuenta ni conexión a Internet para usarla.

## Ejecutar en Windows

1. Abre `actividad1_pablomatiasromanruiz.sln` en Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET** y el SDK de **.NET Framework 4.8**. Restaura los paquetes NuGet.
2. Selecciona `RegistroPersonas.Windows` como proyecto de inicio y presiona **F5**. También puedes ejecutar `RegistroPersonas.Windows.exe` desde la carpeta de binarios de la entrega. Conserva las DLL junto al ejecutable.

[Descargas de la actividad: ZIP, PDF y video](https://github.com/pablomromandeveloper-tech/actividad1_pablomatiasromanruiz/releases/tag/v1.0).

## Proyecto para Android

En `src/RegistroPersonas.Android/` está el proyecto clásico de Xamarin.Android, que utiliza la misma página de Xamarin.Forms. Requiere un entorno legado con Xamarin.Android y Android SDK 33, por ejemplo una instalación de Visual Studio 2022 que conserve la carga de Xamarin. Abre o agrega `RegistroPersonas.Android.csproj` en ese entorno y selecciónalo como proyecto de inicio. No es un proyecto de .NET MAUI; Visual Studio 2026 ya no incluye el compilador clásico de Xamarin.Android.

## Página principal

La página `src/RegistroPersonas/PMRR_index.xaml` lleva las iniciales **PMRR**. Su archivo asociado, `PMRR_index.xaml.cs`, conecta el formulario, la lista y el almacenamiento.

Usa solo registros ficticios en demostraciones. El XML se guarda localmente sin cifrado: no se recomienda para datos personales reales.
