using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SqlEncodingFixer.ConsoleApp.Services;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
    .Build();

var services = new ServiceCollection();

// Registrar servicios
var logFilePath = configuration["LogFilePath"] ?? "Logs/SqlEncodingFixer.log";
services.AddSingleton<ILoggingService>(new LoggingService(logFilePath));
services.AddSingleton<IEncodingDetectionService, EncodingDetectionService>();
services.AddSingleton<IFileAnalysisService, FileAnalysisService>();
services.AddSingleton<IFileProcessingService, FileProcessingService>();
services.AddSingleton<IArgumentParserService, ArgumentParserService>();

var serviceProvider = services.BuildServiceProvider();
var loggingService = serviceProvider.GetRequiredService<ILoggingService>();
var argumentParser = serviceProvider.GetRequiredService<IArgumentParserService>();
var fileAnalysisService = serviceProvider.GetRequiredService<IFileAnalysisService>();
var fileProcessingService = serviceProvider.GetRequiredService<IFileProcessingService>();

try
{
    loggingService.LogInfo("=== Iniciando SqlEncodingFixer ===");

    // Parsear argumentos
    var options = argumentParser.ParseArguments(args);
    loggingService.LogInfo($"Directorio: {options.SourceDirectory}");
    loggingService.LogInfo($"Extensión: {options.FileExtension}");
    loggingService.LogInfo($"Retorno de carro objetivo: {options.TargetLineEnding}");

    // Validar directorio
    if (!Directory.Exists(options.SourceDirectory))
    {
        throw new DirectoryNotFoundException($"El directorio no existe: {options.SourceDirectory}");
    }

    // Analizar archivos
    loggingService.LogInfo("Analizando archivos...");
    var analyzedFiles = await fileAnalysisService.AnalyzeFilesAsync(
        options.SourceDirectory,
        options.FileExtension,
        options.TargetLineEnding);

    if (analyzedFiles.Count == 0)
    {
        loggingService.LogWarning($"No se encontraron archivos con extensión '.{options.FileExtension}' en el directorio.");
        return;
    }

    // Mostrar resultados
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"═══════════════════════════════════════════════════════════════");
    Console.WriteLine($"ANÁLISIS DE ARCHIVOS - {analyzedFiles.Count} archivos encontrados");
    Console.WriteLine($"═══════════════════════════════════════════════════════════════");
    Console.ResetColor();

    var filesNeedingUpdate = new List<string>();
    var correctFiles = 0;

    foreach (var file in analyzedFiles.OrderBy(f => f.FileName))
    {
        var statusColor = file.IsCorrect ? ConsoleColor.Green : ConsoleColor.Yellow;
        var statusText = file.IsCorrect ? "✓" : "✗";

        Console.ForegroundColor = statusColor;
        Console.Write($"{statusText} ");
        Console.ResetColor();

        Console.Write($"{file.FileName,-50} ");
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write($"[{file.DetectedEncoding.EncodingName,-15}] ");
        Console.Write($"[{file.LineEnding,-4}]");
        Console.ResetColor();

        if (!file.IsCorrect)
        {
            filesNeedingUpdate.Add(file.FilePath);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(" (Requiere actualización)");
            Console.ResetColor();
        }
        else
        {
            correctFiles++;
        }

        Console.WriteLine();
    }

    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"Resumen: {correctFiles}/{analyzedFiles.Count} archivos correctos, {filesNeedingUpdate.Count} requieren actualización");
    Console.ResetColor();

    // Si hay archivos que actualizar, preguntar confirmación
    if (filesNeedingUpdate.Any())
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("¿Deseas proceder con la actualización de los archivos? (S/N): ");
        Console.ResetColor();

        var response = Console.ReadLine()?.ToUpperInvariant();

        if (response != "S" && response != "YES")
        {
            loggingService.LogInfo("Operación cancelada por el usuario.");
            Console.WriteLine("Operación cancelada.");
            return;
        }

        // Crear directorio de backup
        var backupDir = options.BackupDirectory ?? Path.Combine(options.SourceDirectory, "Backups");
        backupDir = Path.Combine(backupDir, $"Backup_{DateTime.Now:yyyyMMdd_HHmmss}");

        loggingService.LogInfo($"Creando backup en: {backupDir}");
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Procesando archivos...");
        Console.ResetColor();

        // Procesar archivos
        var filesToProcess = analyzedFiles.Where(f => !f.IsCorrect).ToList();
        var processedFiles = await fileProcessingService.ProcessFilesAsync(filesToProcess, options.TargetLineEnding, backupDir);

        // Generar reporte
        var reportPath = await fileProcessingService.GenerateReportAsync(
            analyzedFiles,
            options.SourceDirectory,
            options.TargetLineEnding);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"═══════════════════════════════════════════════════════════════");
        Console.WriteLine($"ACTUALIZACIÓN COMPLETADA");
        Console.WriteLine($"═══════════════════════════════════════════════════════════════");
        Console.ResetColor();
        Console.WriteLine($"Archivos procesados: {processedFiles.Count}");
        Console.WriteLine($"Copia de seguridad: {backupDir}");
        Console.WriteLine($"Reporte generado: {reportPath}");
        Console.WriteLine();

        loggingService.LogInfo("Archivos procesados correctamente.");
        loggingService.LogInfo($"Reporte guardado en: {reportPath}");
    }
    else
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Todos los archivos tienen el encoding y retorno de carro correcto. ✓");
        Console.ResetColor();
    }

    loggingService.LogInfo("=== SqlEncodingFixer finalizado correctamente ===");
}
catch (ArgumentException ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error: {ex.Message}");
    Console.ResetColor();
    loggingService.LogError(ex.Message);
    Environment.Exit(1);
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Error inesperado: {ex.Message}");
    Console.ResetColor();
    loggingService.LogError($"Error inesperado: {ex}");
    Environment.Exit(1);
}
