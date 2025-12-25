using SqlEncodingFixer.ConsoleApp.Models;
using SqlEncodingFixer.ConsoleApp.Services;
using System.Text;

namespace SqlEncodingFixer.IntegrationTests;

public class FileProcessingIntegrationTests : IDisposable
{
    private readonly string _testDirectory;
    private readonly string _backupDirectory;
    private readonly ILoggingService _loggingService;
    private readonly IEncodingDetectionService _encodingDetectionService;
    private readonly IFileAnalysisService _fileAnalysisService;
    private readonly IFileProcessingService _fileProcessingService;

    public FileProcessingIntegrationTests()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), $"SqlEncodingFixer_Test_{Guid.NewGuid()}");
        _backupDirectory = Path.Combine(_testDirectory, "Backups");
        Directory.CreateDirectory(_testDirectory);

        var logPath = Path.Combine(_testDirectory, "test.log");
        _loggingService = new LoggingService(logPath);
        _encodingDetectionService = new EncodingDetectionService();
        _fileAnalysisService = new FileAnalysisService(_encodingDetectionService);
        _fileProcessingService = new FileProcessingService(_encodingDetectionService, _loggingService);
    }

    [Fact]
    public async Task ProcessFiles_ConvertsCRLFtoLF_Success()
    {
        // Arrange
        var testFile = Path.Combine(_testDirectory, "test.sql");
        var crlfContent = "SELECT * FROM Users\r\nWHERE Active = 1";
        await File.WriteAllTextAsync(testFile, crlfContent, Encoding.UTF8);

        var fileInfo = new SqlFileInfo
        {
            FilePath = testFile,
            FileName = "test.sql",
            DetectedEncoding = Encoding.UTF8,
            LineEnding = "CRLF",
            IsCorrect = false
        };

        // Act
        var result = await _fileProcessingService.ProcessFilesAsync(new List<SqlFileInfo> { fileInfo }, "LF", _backupDirectory);

        // Assert
        Assert.NotEmpty(result);
        Assert.True(result[0].IsCorrect);
        Assert.Equal("LF", result[0].LineEnding);

        // Verificar que el archivo se actualizó correctamente
        var updatedContent = await File.ReadAllBytesAsync(testFile);
        Assert.DoesNotContain((byte)0x0D, updatedContent); // No debe contener CR
    }

    [Fact]
    public async Task ProcessFiles_ConvertsEncodingToUTF8_Success()
    {
        // Arrange
        var testFile = Path.Combine(_testDirectory, "test_ansi.sql");
        var ansiContent = Encoding.GetEncoding("Windows-1252").GetBytes("SELECT * FROM Database");
        await File.WriteAllBytesAsync(testFile, ansiContent);

        var fileInfo = new SqlFileInfo
        {
            FilePath = testFile,
            FileName = "test_ansi.sql",
            DetectedEncoding = Encoding.GetEncoding("Windows-1252"),
            LineEnding = "LF",
            IsCorrect = false
        };

        // Act
        var result = await _fileProcessingService.ProcessFilesAsync(new List<SqlFileInfo> { fileInfo }, "LF", _backupDirectory);

        // Assert
        Assert.NotEmpty(result);
        Assert.True(result[0].IsCorrect);
        Assert.Equal(Encoding.UTF8, result[0].DetectedEncoding);
    }

    [Fact]
    public async Task ProcessFiles_CreatesBackup_Success()
    {
        // Arrange
        var testFile = Path.Combine(_testDirectory, "test.sql");
        var content = "SELECT 1\r\n";
        await File.WriteAllTextAsync(testFile, content, Encoding.UTF8);

        var fileInfo = new SqlFileInfo
        {
            FilePath = testFile,
            FileName = "test.sql",
            DetectedEncoding = Encoding.UTF8,
            LineEnding = "CRLF",
            IsCorrect = false
        };

        // Act
        await _fileProcessingService.ProcessFilesAsync(new List<SqlFileInfo> { fileInfo }, "LF", _backupDirectory);

        // Assert
        var backupFiles = Directory.GetFiles(_backupDirectory);
        Assert.NotEmpty(backupFiles);
        Assert.Contains("test.sql", backupFiles[0]);
    }

    [Fact]
    public async Task AnalyzeAndProcess_CompleteWorkflow_Success()
    {
        // Arrange - Crear varios archivos de prueba
        var files = new[]
        {
            ("file1.sql", "SELECT 1\r\n", Encoding.UTF8), // CRLF - necesita conversión
            ("file2.sql", "SELECT 2\n", Encoding.UTF8),   // LF - correcto
            ("file3.sql", "SELECT 3\r\n", Encoding.GetEncoding("Windows-1252")) // ANSI - necesita conversión
        };

        foreach (var (name, content, encoding) in files)
        {
            var filePath = Path.Combine(_testDirectory, name);
            await File.WriteAllBytesAsync(filePath, encoding.GetBytes(content));
        }

        // Act - Analizar archivos
        var analyzedFiles = await _fileAnalysisService.AnalyzeFilesAsync(_testDirectory, "sql", "LF");

        // Assert análisis
        Assert.Equal(3, analyzedFiles.Count);
        var incorrectFiles = analyzedFiles.Where(f => !f.IsCorrect).ToList();
        Assert.Equal(2, incorrectFiles.Count);

        // Act - Procesar archivos
        var processedFiles = await _fileProcessingService.ProcessFilesAsync(incorrectFiles, "LF", _backupDirectory);

        // Assert procesamiento
        Assert.All(processedFiles, f => Assert.True(f.IsCorrect));
    }

    [Fact]
    public async Task GenerateReport_ContainsFileInformation_Success()
    {
        // Arrange
        var testFile = Path.Combine(_testDirectory, "test.sql");
        await File.WriteAllTextAsync(testFile, "SELECT 1", Encoding.UTF8);

        var fileInfo = new SqlFileInfo
        {
            FilePath = testFile,
            FileName = "test.sql",
            DetectedEncoding = Encoding.UTF8,
            LineEnding = "LF",
            IsCorrect = true
        };

        // Act
        var reportPath = await _fileProcessingService.GenerateReportAsync(new List<SqlFileInfo> { fileInfo }, _testDirectory, "LF");

        // Assert
        Assert.True(File.Exists(reportPath));
        var reportContent = await File.ReadAllTextAsync(reportPath);
        Assert.Contains("Informe de Corrección", reportContent);
        Assert.Contains("test.sql", reportContent);
        Assert.Contains("UTF-8", reportContent);
    }

    [Fact]
    public async Task ProcessFiles_MultipleFilesWithDifferentIssues_Success()
    {
        // Arrange
        var files = new List<SqlFileInfo>();
        for (int i = 0; i < 5; i++)
        {
            var filePath = Path.Combine(_testDirectory, $"test{i}.sql");
            var content = $"SELECT {i}\r\n";
            await File.WriteAllTextAsync(filePath, content, Encoding.UTF8);

            files.Add(new SqlFileInfo
            {
                FilePath = filePath,
                FileName = $"test{i}.sql",
                DetectedEncoding = Encoding.UTF8,
                LineEnding = "CRLF",
                IsCorrect = false
            });
        }

        // Act
        var result = await _fileProcessingService.ProcessFilesAsync(files, "LF", _backupDirectory);

        // Assert
        Assert.Equal(5, result.Count);
        Assert.All(result, f => Assert.True(f.IsCorrect));
    }

    public void Dispose()
    {
        // Limpiar archivos temporales
        try
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, recursive: true);
            }
        }
        catch
        {
            // Ignorar errores al limpiar
        }
    }
}
