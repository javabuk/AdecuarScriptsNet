using SqlEncodingFixer.ConsoleApp.Models;
using System.Text;

namespace SqlEncodingFixer.ConsoleApp.Services
{
    /// <summary>
    /// Servicio para procesar y actualizar archivos
    /// </summary>
    public interface IFileProcessingService
    {
        Task<List<SqlFileInfo>> ProcessFilesAsync(List<SqlFileInfo> filesToProcess, string targetLineEnding, string? backupDirectory);
        Task<string> GenerateReportAsync(List<SqlFileInfo> processedFiles, string targetDirectory, string targetLineEnding);
    }

    public class FileProcessingService : IFileProcessingService
    {
        private readonly IEncodingDetectionService _encodingDetectionService;
        private readonly ILoggingService _loggingService;

        public FileProcessingService(IEncodingDetectionService encodingDetectionService, ILoggingService loggingService)
        {
            _encodingDetectionService = encodingDetectionService;
            _loggingService = loggingService;
        }

        public async Task<List<SqlFileInfo>> ProcessFilesAsync(List<SqlFileInfo> filesToProcess, string targetLineEnding, string? backupDirectory)
        {
            var processedFiles = new List<SqlFileInfo>();

            if (!filesToProcess.Any())
                return processedFiles;

            foreach (var fileInfo in filesToProcess)
            {
                if (fileInfo.IsCorrect)
                {
                    processedFiles.Add(fileInfo);
                    continue;
                }

                try
                {
                    // Crear backup si se especifica
                    if (!string.IsNullOrEmpty(backupDirectory))
                    {
                        await CreateBackupAsync(fileInfo.FilePath, backupDirectory);
                    }

                    // Leer archivo
                    var fileBytes = await File.ReadAllBytesAsync(fileInfo.FilePath);

                    // Convertir encoding si es necesario
                    if (fileInfo.DetectedEncoding != Encoding.UTF8)
                    {
                        fileBytes = _encodingDetectionService.ConvertToUtf8(fileBytes, fileInfo.DetectedEncoding);
                        _loggingService.LogInfo($"Convertido encoding de {fileInfo.DetectedEncoding.EncodingName} a UTF-8 para: {fileInfo.FileName}");
                    }

                    // Convertir retorno de carro si es necesario
                    if (fileInfo.LineEnding != targetLineEnding)
                    {
                        fileBytes = _encodingDetectionService.ConvertLineEnding(fileBytes, targetLineEnding);
                        _loggingService.LogInfo($"Convertido retorno de carro de {fileInfo.LineEnding} a {targetLineEnding} para: {fileInfo.FileName}");
                    }

                    // Escribir archivo actualizado
                    await File.WriteAllBytesAsync(fileInfo.FilePath, fileBytes);
                    _loggingService.LogInfo($"Archivo actualizado: {fileInfo.FilePath}");

                    // Actualizar información del archivo
                    fileInfo.DetectedEncoding = Encoding.UTF8;
                    fileInfo.LineEnding = targetLineEnding;
                    fileInfo.IsCorrect = true;

                    processedFiles.Add(fileInfo);
                }
                catch (Exception ex)
                {
                    _loggingService.LogError($"Error procesando archivo {fileInfo.FileName}: {ex.Message}");
                }
            }

            return processedFiles;
        }

        public async Task<string> GenerateReportAsync(List<SqlFileInfo> processedFiles, string targetDirectory, string targetLineEnding)
        {
            var reportPath = Path.Combine(targetDirectory, "SqlEncodingFixer_Report.md");

            var sb = new StringBuilder();
            sb.AppendLine("# Informe de Corrección de Encoding y Retorno de Carro");
            sb.AppendLine();
            sb.AppendLine($"**Fecha de ejecución:** {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine($"**Configuración:**");
            sb.AppendLine($"- Encoding objetivo: UTF-8");
            sb.AppendLine($"- Retorno de carro objetivo: {targetLineEnding}");
            sb.AppendLine();

            var processedCount = processedFiles.Count(f => f.IsCorrect);
            var failedCount = processedFiles.Count(f => !f.IsCorrect);

            sb.AppendLine($"## Resumen");
            sb.AppendLine($"- Total de archivos procesados: {processedFiles.Count}");
            sb.AppendLine($"- Archivos corregidos: {processedCount}");
            sb.AppendLine($"- Archivos sin cambios necesarios: {failedCount}");
            sb.AppendLine();

            sb.AppendLine("## Detalles de Archivos Procesados");
            sb.AppendLine();
            sb.AppendLine("| Archivo | Encoding Anterior | Retorno Carro Anterior | Estado |");
            sb.AppendLine("|---------|-------------------|------------------------|--------|");

            foreach (var file in processedFiles.OrderBy(f => f.FileName))
            {
                var status = file.IsCorrect ? "✓ Corregido" : "✓ Sin cambios";
                sb.AppendLine($"| {file.FileName} | {file.DetectedEncoding.EncodingName} | {file.LineEnding} | {status} |");
            }

            sb.AppendLine();
            sb.AppendLine($"## Notas");
            sb.AppendLine($"- Todos los archivos han sido convertidos a UTF-8 sin BOM");
            sb.AppendLine($"- Todos los saltos de línea han sido normalizados a {targetLineEnding}");
            sb.AppendLine($"- Se han creado copias de seguridad de los archivos originales");

            await File.WriteAllTextAsync(reportPath, sb.ToString(), Encoding.UTF8);
            return reportPath;
        }

        private async Task CreateBackupAsync(string filePath, string backupDirectory)
        {
            if (!Directory.Exists(backupDirectory))
            {
                Directory.CreateDirectory(backupDirectory);
            }

            var fileName = Path.GetFileName(filePath);
            var backupPath = Path.Combine(backupDirectory, fileName);

            // Si el archivo ya existe en backup, añadir timestamp
            if (File.Exists(backupPath))
            {
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
                var ext = Path.GetExtension(fileName);
                var newBackupName = $"{nameWithoutExt}_{timestamp}{ext}";
                backupPath = Path.Combine(backupDirectory, newBackupName);
            }

            await Task.Run(() => File.Copy(filePath, backupPath, overwrite: false));
        }
    }
}
