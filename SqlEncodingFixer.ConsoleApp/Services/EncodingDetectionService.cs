using System.Text;

namespace SqlEncodingFixer.ConsoleApp.Services
{
    /// <summary>
    /// Servicio para detectar y analizar encoding y tipo de retorno de carro
    /// </summary>
    public interface IEncodingDetectionService
    {
        Encoding DetectEncoding(byte[] fileBytes);
        string DetectLineEnding(byte[] fileBytes);
        byte[] ConvertToUtf8(byte[] fileBytes, Encoding sourceEncoding);
        byte[] ConvertLineEnding(byte[] fileBytes, string targetLineEnding);
    }

    public class EncodingDetectionService : IEncodingDetectionService
    {
        /// <summary>
        /// Detecta el encoding del archivo analizando su contenido y BOM
        /// </summary>
        public Encoding DetectEncoding(byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                return Encoding.UTF8;

            // Revisar BOM (Byte Order Mark)
            if (fileBytes.Length >= 3 && fileBytes[0] == 0xEF && fileBytes[1] == 0xBB && fileBytes[2] == 0xBF)
                return Encoding.UTF8;

            if (fileBytes.Length >= 2 && fileBytes[0] == 0xFF && fileBytes[1] == 0xFE)
                return Encoding.Unicode; // UTF-16 LE

            if (fileBytes.Length >= 2 && fileBytes[0] == 0xFE && fileBytes[1] == 0xFF)
                return Encoding.BigEndianUnicode; // UTF-16 BE

            if (fileBytes.Length >= 4 && fileBytes[0] == 0x00 && fileBytes[1] == 0x00 && fileBytes[2] == 0xFE && fileBytes[3] == 0xFF)
                return Encoding.UTF32; // UTF-32 BE

            if (fileBytes.Length >= 4 && fileBytes[0] == 0xFF && fileBytes[1] == 0xFE && fileBytes[2] == 0x00 && fileBytes[3] == 0x00)
                return Encoding.UTF32; // UTF-32 LE

            // Intenta detectar por análisis de contenido
            return TryDetectEncodingByContent(fileBytes);
        }

        /// <summary>
        /// Detecta el tipo de retorno de carro (LF o CRLF)
        /// </summary>
        public string DetectLineEnding(byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                return "LF";

            // Buscar CRLF (\r\n = 0x0D 0x0A)
            for (int i = 0; i < fileBytes.Length - 1; i++)
            {
                if (fileBytes[i] == 0x0D && fileBytes[i + 1] == 0x0A)
                    return "CRLF";
            }

            // Buscar LF (\n = 0x0A)
            for (int i = 0; i < fileBytes.Length; i++)
            {
                if (fileBytes[i] == 0x0A)
                    return "LF";
            }

            // Buscar CR (\r = 0x0D) - antiguo estándar Mac
            for (int i = 0; i < fileBytes.Length; i++)
            {
                if (fileBytes[i] == 0x0D)
                    return "CR";
            }

            return "LF"; // Por defecto
        }

        /// <summary>
        /// Convierte el contenido del archivo a UTF-8
        /// </summary>
        public byte[] ConvertToUtf8(byte[] fileBytes, Encoding sourceEncoding)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                return fileBytes;

            try
            {
                string content = sourceEncoding.GetString(fileBytes);
                return Encoding.UTF8.GetBytes(content);
            }
            catch
            {
                // Si hay error, retorna los bytes originales
                return fileBytes;
            }
        }

        /// <summary>
        /// Convierte el tipo de retorno de carro
        /// </summary>
        public byte[] ConvertLineEnding(byte[] fileBytes, string targetLineEnding)
        {
            if (fileBytes == null || fileBytes.Length == 0)
                return fileBytes;

            using (var ms = new MemoryStream())
            {
                for (int i = 0; i < fileBytes.Length; i++)
                {
                    if (fileBytes[i] == 0x0D) // CR
                    {
                        if (i + 1 < fileBytes.Length && fileBytes[i + 1] == 0x0A) // CRLF
                        {
                            // Saltamos el CR, la siguiente iteración manejará el LF
                            continue;
                        }
                        // CR solo (antiguo Mac)
                        if (targetLineEnding == "LF")
                        {
                            ms.WriteByte(0x0A); // Escribir LF
                        }
                        else if (targetLineEnding == "CRLF")
                        {
                            ms.WriteByte(0x0D);
                            ms.WriteByte(0x0A);
                        }
                    }
                    else if (fileBytes[i] == 0x0A) // LF
                    {
                        // Verificar si es parte de CRLF
                        if (i > 0 && fileBytes[i - 1] == 0x0D)
                        {
                            // Es parte de CRLF
                            if (targetLineEnding == "LF")
                            {
                                // Ya escribimos el LF en la iteración anterior
                                continue;
                            }
                            else if (targetLineEnding == "CRLF")
                            {
                                ms.WriteByte(0x0A); // Completar CRLF
                            }
                        }
                        else
                        {
                            // LF sin CR
                            if (targetLineEnding == "CRLF")
                            {
                                ms.WriteByte(0x0D);
                                ms.WriteByte(0x0A);
                            }
                            else
                            {
                                ms.WriteByte(0x0A);
                            }
                        }
                    }
                    else
                    {
                        ms.WriteByte(fileBytes[i]);
                    }
                }

                return ms.ToArray();
            }
        }

        private Encoding TryDetectEncodingByContent(byte[] fileBytes)
        {
            // Intenta decodificar como UTF-8
            try
            {
                var decoder = Encoding.UTF8.GetDecoder();
                var chars = new char[Encoding.UTF8.GetMaxCharCount(fileBytes.Length)];
                decoder.GetChars(fileBytes, 0, fileBytes.Length, chars, 0, flush: true);
                return Encoding.UTF8;
            }
            catch
            {
                // Si falla, intenta con Windows-1252
                try
                {
                    Encoding.GetEncoding("Windows-1252").GetString(fileBytes);
                    return Encoding.GetEncoding("Windows-1252");
                }
                catch
                {
                    return Encoding.ASCII;
                }
            }
        }
    }
}
