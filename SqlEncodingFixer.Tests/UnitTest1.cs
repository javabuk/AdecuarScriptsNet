using SqlEncodingFixer.ConsoleApp.Services;
using System.Text;

namespace SqlEncodingFixer.Tests;

public class EncodingDetectionServiceTests
{
    [Fact]
    public void DetectEncoding_WithUTF8BOM_ReturnsUTF8()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var utf8WithBom = new byte[] { 0xEF, 0xBB, 0xBF, 0x48, 0x65, 0x6C, 0x6C, 0x6F }; // UTF-8 BOM + "Hello"

        // Act
        var encoding = service.DetectEncoding(utf8WithBom);

        // Assert
        Assert.Equal(Encoding.UTF8, encoding);
    }

    [Fact]
    public void DetectEncoding_WithUnicodeBOM_ReturnsUnicode()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var unicodeLe = new byte[] { 0xFF, 0xFE, 0x48, 0x00, 0x65, 0x00 }; // UTF-16 LE BOM + "He"

        // Act
        var encoding = service.DetectEncoding(unicodeLe);

        // Assert
        Assert.Equal(Encoding.Unicode, encoding);
    }

    [Fact]
    public void DetectLineEnding_WithCRLF_ReturnsCRLF()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var crlfContent = new byte[] { 0x48, 0x69, 0x0D, 0x0A, 0x4C, 0x6F }; // "Hi\r\nLo"

        // Act
        var lineEnding = service.DetectLineEnding(crlfContent);

        // Assert
        Assert.Equal("CRLF", lineEnding);
    }

    [Fact]
    public void DetectLineEnding_WithLF_ReturnsLF()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var lfContent = new byte[] { 0x48, 0x69, 0x0A, 0x4C, 0x6F }; // "Hi\nLo"

        // Act
        var lineEnding = service.DetectLineEnding(lfContent);

        // Assert
        Assert.Equal("LF", lineEnding);
    }

    [Fact]
    public void ConvertLineEnding_FromCRLFtoLF_Success()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var crlfContent = new byte[] { 0x48, 0x69, 0x0D, 0x0A, 0x4C, 0x6F }; // "Hi\r\nLo"

        // Act
        var result = service.ConvertLineEnding(crlfContent, "LF");

        // Assert
        Assert.Equal(new byte[] { 0x48, 0x69, 0x0A, 0x4C, 0x6F }, result);
    }

    [Fact]
    public void ConvertLineEnding_FromLFtoCRLF_Success()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var lfContent = new byte[] { 0x48, 0x69, 0x0A, 0x4C, 0x6F }; // "Hi\nLo"

        // Act
        var result = service.ConvertLineEnding(lfContent, "CRLF");

        // Assert
        Assert.Equal(new byte[] { 0x48, 0x69, 0x0D, 0x0A, 0x4C, 0x6F }, result);
    }

    [Fact]
    public void ConvertToUtf8_FromANSI_Success()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var ansiContent = Encoding.GetEncoding("Windows-1252").GetBytes("Hello");

        // Act
        var result = service.ConvertToUtf8(ansiContent, Encoding.GetEncoding("Windows-1252"));

        // Assert
        var expected = Encoding.UTF8.GetBytes("Hello");
        Assert.Equal(expected, result);
    }

    [Fact]
    public void DetectEncoding_EmptyBytes_ReturnsUTF8()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var emptyBytes = new byte[] { };

        // Act
        var encoding = service.DetectEncoding(emptyBytes);

        // Assert
        Assert.Equal(Encoding.UTF8, encoding);
    }

    [Fact]
    public void DetectLineEnding_EmptyBytes_ReturnsLF()
    {
        // Arrange
        var service = new EncodingDetectionService();
        var emptyBytes = new byte[] { };

        // Act
        var lineEnding = service.DetectLineEnding(emptyBytes);

        // Assert
        Assert.Equal("LF", lineEnding);
    }
}

public class ArgumentParserServiceTests
{
    [Fact]
    public void ParseArguments_OnlyDirectoryProvided_Success()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new[] { "C:\\TestDir" };

        // Act
        var options = service.ParseArguments(args);

        // Assert
        Assert.Equal("C:\\TestDir", options.SourceDirectory);
        Assert.Equal("sql", options.FileExtension);
        Assert.Equal("LF", options.TargetLineEnding);
    }

    [Fact]
    public void ParseArguments_WithExtensionParameter_Success()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new[] { "C:\\TestDir", "--ext=cs" };

        // Act
        var options = service.ParseArguments(args);

        // Assert
        Assert.Equal("C:\\TestDir", options.SourceDirectory);
        Assert.Equal("cs", options.FileExtension);
    }

    [Fact]
    public void ParseArguments_WithLineEndingCRLF_Success()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new[] { "C:\\TestDir", "--lineending=CRLF" };

        // Act
        var options = service.ParseArguments(args);

        // Assert
        Assert.Equal("CRLF", options.TargetLineEnding);
    }

    [Fact]
    public void ParseArguments_InvalidLineEnding_ThrowsException()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new[] { "C:\\TestDir", "--lineending=INVALID" };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.ParseArguments(args));
    }

    [Fact]
    public void ParseArguments_NoArguments_ThrowsException()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new string[] { };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => service.ParseArguments(args));
    }

    [Fact]
    public void ParseArguments_WithBackupDirectory_Success()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new[] { "C:\\TestDir", "--backup=C:\\Backups" };

        // Act
        var options = service.ParseArguments(args);

        // Assert
        Assert.Equal("C:\\Backups", options.BackupDirectory);
    }

    [Fact]
    public void ParseArguments_AllParameters_Success()
    {
        // Arrange
        var service = new ArgumentParserService();
        var args = new[] { "C:\\TestDir", "--ext=sql", "--lineending=LF", "--backup=C:\\Backups" };

        // Act
        var options = service.ParseArguments(args);

        // Assert
        Assert.Equal("C:\\TestDir", options.SourceDirectory);
        Assert.Equal("sql", options.FileExtension);
        Assert.Equal("LF", options.TargetLineEnding);
        Assert.Equal("C:\\Backups", options.BackupDirectory);
    }
}