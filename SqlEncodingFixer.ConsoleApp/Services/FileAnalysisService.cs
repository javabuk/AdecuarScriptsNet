using SqlEncodingFixer.ConsoleApp.Models;

namespace SqlEncodingFixer.ConsoleApp.Services
{
    /// <summary>
    /// Servicio para escanear y analizar archivos
    /// </summary>
    public interface IFileAnalysisService
    {
        Task<List<SqlFileInfo>> AnalyzeFilesAsync(string sourceDirectory, string fileExtension, string targetLineEnding);
        Task<SqlFileInfo> AnalyzeFileAsync(string filePath, string targetLineEnding);
    }

    public class FileAnalysisService : IFileAnalysisService
    {
        private readonly IEncodingDetectionService _encodingDetectionService;

        public FileAnalysisService(IEncodingDetectionService encodingDetectionService)
        {
            _encodingDetectionService = encodingDetectionService;
        }

        public async Task<List<SqlFileInfo>> AnalyzeFilesAsync(string sourceDirectory, string fileExtension, string targetLineEnding)
        {
            var results = new List<SqlFileInfo>();

            if (!Directory.Exists(sourceDirectory))
                return results;

            var files = Directory.GetFiles(sourceDirectory, $"*.{fileExtension}", SearchOption.AllDirectories);

            foreach (var filePath in files)
            {
                var fileInfo = await AnalyzeFileAsync(filePath, targetLineEnding);
                results.Add(fileInfo);
            }

            return results;
        }

        public async Task<SqlFileInfo> AnalyzeFileAsync(string filePath, string targetLineEnding)
        {
            var fileBytes = await File.ReadAllBytesAsync(filePath);
            var encoding = _encodingDetectionService.DetectEncoding(fileBytes);
            var lineEnding = _encodingDetectionService.DetectLineEnding(fileBytes);

            var isCorrect = encoding == System.Text.Encoding.UTF8 && lineEnding == targetLineEnding;

            return new SqlFileInfo
            {
                FilePath = filePath,
                FileName = Path.GetFileName(filePath),
                DetectedEncoding = encoding,
                LineEnding = lineEnding,
                IsCorrect = isCorrect,
                FileSizeBytes = fileBytes.Length
            };
        }
    }
}
