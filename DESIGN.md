# Registro de personas

Ejercicio académico: ingresar un contacto, confirmar que se guardó y comprobar su grupo de edad y el total. El público asumido es un estudiante y quien evalúa el ejercicio. No hay marca previa ni investigación con usuarios. La aplicación no envía los datos a Internet; las capturas usan datos ficticios.

## Dirección

Una libreta de registro: el formulario y el listado comparten el mismo eje, y la franja de cabecera de la tabla separa con claridad los campos de sus valores. Sin tarjetas repetidas, iconos decorativos ni animaciones propias.

| Rol | Color |
| --- | --- |
| Fondo | `#F4F7F7` |
| Superficie de filas | `#FFFFFF` |
| Tinta | `#182D35` |
| Texto secundario | `#465F66` |
| Acción y cabecera | `#07564F` |
| Separador decorativo | `#D3E0DF` |
| Error | `#9E2F24` |

Tipografía nativa: 32 para título, 21 para secciones, 14–16 para lectura y 13 para ayuda y cabeceras. Márgenes de 16–30 unidades y separación de 8–24. Etiquetas persistentes y nombres accesibles. Controles de al menos 48 de alto; foco nativo, mensaje textual y foco en el primer campo inválido. El estado vacío indica qué hacer, y el contador cambia solo después de guardar.

Por debajo de 580 unidades, el formulario pasa de dos columnas a una. La tabla conserva sus seis columnas y permite desplazamiento horizontal cuando no caben. Fuente de referencia: catálogo local UI/UX Pro Max, patrones de etiquetas visibles, áreas táctiles, teclado de entrada y recuperación de errores.

## Verificación

Compilación Release de Xamarin.Forms/WPF, sin advertencias ni errores. App real capturada en ventanas de 1000×840, 768×882 (altura limitada por el escritorio) y 390×844. Se corrigieron el encabezado duplicado, la visibilidad de la última fila y los bordes recortados a 390. Se verificó por automatización nativa el rechazo de 121 años, el foco devuelto al campo Edad, la recuperación del formulario, el contador de tres registros, el desplazamiento horizontal y la recarga de datos al reabrir.

Contraste calculado de los colores principales sobre el fondo: tinta 13,30:1; texto secundario 6,31:1; acción 7,95:1; error 6,75:1; blanco sobre acción 8,56:1. No se probó en dispositivo Android ni con lector de pantalla; las vistas estrechas corresponden a Windows. No se hizo un perfil de rendimiento.
