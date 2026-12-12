using System.Globalization;

namespace ClinicEx_2024.Clases
{
    /// <summary>
    /// Acceso a Excel por enlace tardío (COM dinámico). No necesita ensamblados de Office
    /// (office.dll / Interop); solo requiere tener Microsoft Excel instalado en el equipo.
    /// </summary>
    internal static class ExcelCom
    {
        // Constantes de Excel usadas (XlFindLookIn, XlLookAt, XlSearchOrder, etc.)
        public const int xlValues = -4163;
        public const int xlPart = 2;
        public const int xlByRows = 1;
        public const int xlNext = 1;
        public const int xlTypePDF = 0;
        public const int xlShiftDown = -4121;
        public const int xlContinuous = 1;
        public const int xlEdgeLeft = 7;
        public const int xlEdgeTop = 8;
        public const int xlEdgeBottom = 9;
        public const int xlEdgeRight = 10;

        /// <summary>Campos de texto largo que se reparten en varias filas combinadas.</summary>
        public static readonly HashSet<string> CamposLargos = new()
        {
            "{PadecimientoActual}",
            "{AntecedentesImportancia}",
            "{Hallazgos}",
            "{PruebasDiag}",
            "{Diagnostico}",
            "{Tratamiento}",
            "{Pronostico}",
        };

        public static dynamic CrearApp()
        {
            var tipo =
                Type.GetTypeFromProgID("Excel.Application")
                ?? throw new InvalidOperationException(
                    "Microsoft Excel no está instalado en este equipo."
                );
            return Activator.CreateInstance(tipo)!;
        }

        /// <summary>Reemplaza la primera aparición del marcador. {Fecha} recibe un número de serie OLE.</summary>
        public static void ReemplazarSimple(dynamic sheet, string marcador, string valor)
        {
            if (sheet == null || string.IsNullOrEmpty(marcador))
                return;

            dynamic range = sheet.Cells.Find(
                marcador,
                Type.Missing,
                Type.Missing,
                Type.Missing,
                Type.Missing,
                xlNext,
                Type.Missing,
                Type.Missing,
                Type.Missing
            );
            if (range == null)
                return;

            if ((bool)range.MergeCells)
                range.UnMerge();

            if (marcador == "{Fecha}")
            {
                // Se escribe como texto ya formateado (dd/MM/yyyy). Con NumberFormat = "dd/MM/yyyy"
                // Excel en español no reconoce "yyyy" (usa "aaaa") y mostraba "yyyy" literal.
                range.NumberFormat = "@";
                range.Value2 = valor;
                range.Columns.AutoFit();
            }
            else
            {
                range.Value2 = valor;
            }
        }

        /// <summary>Escribe el nombre y la cédula del médico en los marcadores {Medico} y {Cedula}.</summary>
        public static void RellenarMedico(dynamic sheet)
        {
            ReemplazarSimple(sheet, "{Medico}", DatosMedico.Nombre);
            ReemplazarSimple(sheet, "{Cedula}", "Cédula Profesional: " + DatosMedico.Cedula);
        }

        /// <summary>
        /// Escribe un texto largo repartiéndolo en filas nuevas (217 caracteres por fila),
        /// insertando filas y combinando 10 columnas.
        /// </summary>
        public static void ReemplazarTextoLargo(dynamic sheet, string marcador, string valor)
        {
            if (sheet == null || string.IsNullOrEmpty(marcador) || !CamposLargos.Contains(marcador))
                return;
            valor ??= "";

            dynamic range = sheet.UsedRange;
            dynamic foundRange = range.Find(
                marcador,
                Type.Missing,
                xlValues,
                xlPart,
                xlByRows,
                xlNext,
                false,
                false,
                Type.Missing
            );
            if (foundRange == null)
                return;

            string primeraDireccion = (string)foundRange.Address;
            do
            {
                foundRange.Value2 = valor;
                foundRange.WrapText = true;

                const int maxCharsPerRow = 217;
                int rowsNeeded = (int)Math.Ceiling((double)valor.Length / maxCharsPerRow);
                int initialRow = (int)foundRange.Row;
                int column = (int)foundRange.Column;

                for (int i = 0; i < rowsNeeded - 1; i++)
                {
                    sheet.Rows[initialRow + i + 1, Type.Missing].Insert(xlShiftDown);
                    dynamic celda = sheet.Cells[initialRow + i + 1, column];
                    celda.Resize[1, 10].Merge(Type.Missing);
                    celda.WrapText = true;
                }

                for (int j = 0; j < rowsNeeded; j++)
                {
                    string parte = valor.Substring(
                        j * maxCharsPerRow,
                        Math.Min(maxCharsPerRow, valor.Length - j * maxCharsPerRow)
                    );
                    dynamic rango = sheet.Cells[initialRow + j, column].Resize[1, 10];
                    rango.Value2 = parte;
                    rango.WrapText = true;
                    rango.Merge(Type.Missing);
                    rango.EntireRow.AutoFit();
                }

                foundRange.Resize[1, 10].Merge(Type.Missing);
                foundRange = range.FindNext(foundRange);
            } while (foundRange != null && (string)foundRange.Address != primeraDireccion);
        }

        public static void MarcarBordes(dynamic rango)
        {
            rango.Borders[xlEdgeBottom].LineStyle = xlContinuous;
            rango.Borders[xlEdgeTop].LineStyle = xlContinuous;
            rango.Borders[xlEdgeLeft].LineStyle = xlContinuous;
            rango.Borders[xlEdgeRight].LineStyle = xlContinuous;
        }

        public static void Liberar(params object?[] objetos)
        {
            foreach (var o in objetos)
            {
                try
                {
                    if (o != null && System.Runtime.InteropServices.Marshal.IsComObject(o))
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(o);
                }
                catch (Exception) { }
            }
        }
    }

    /// <summary>Datos del médico que firma la consulta (única fuente: pantalla y reporte).</summary>
    internal static class DatosMedico
    {
        public const string Nombre = "FABIOLA ALEJANDRA MARQUEZ CADENA";
        public const string Cedula = "4443217";
    }
}
