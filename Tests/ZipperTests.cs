using System;
using System.IO;
using System.IO.Compression;
using Xunit;
using Zipme;
using Zipme.Models;

namespace Zipme.Tests;

public class ZipperTests : IDisposable
{
    private readonly string _tempRoot;

    public ZipperTests()
    {
        _tempRoot = Path.Combine(Path.GetTempPath(), "zipme_tests_" + Guid.NewGuid());
        Directory.CreateDirectory(_tempRoot);
    }

    [Fact]
    public void Zip_CreatesZipFileWithContents()
    {
        // Arrange: create source folder with files and subfolder
        var source = Path.Combine(_tempRoot, "source");
        Directory.CreateDirectory(source);
        File.WriteAllText(Path.Combine(source, "file1.txt"), "hello");
        var sub = Path.Combine(source, "sub");
        Directory.CreateDirectory(sub);
        File.WriteAllText(Path.Combine(sub, "file2.txt"), "data");

        var args = new Arguments { SourceFolder = source, DestinationFolder = null };

        // Act
        var result = Zipper.Zip(args);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.False(string.IsNullOrWhiteSpace(result.Path));
        Assert.True(File.Exists(result.Path));

        using var zip = ZipFile.OpenRead(result.Path);
        // Expect at least the two files we created
        Assert.Contains(zip.Entries, e => e.FullName.EndsWith("file1.txt", StringComparison.OrdinalIgnoreCase));
        Assert.Contains(zip.Entries, e => e.FullName.Replace('\\','/').EndsWith("sub/file2.txt", StringComparison.OrdinalIgnoreCase));
    }

    public void Dispose()
    {
        // cleanup temp files/folders
        try
        {
            if (Directory.Exists(_tempRoot)) Directory.Delete(_tempRoot, true);

            // Also attempt to delete any created zip beside source
            var possibleZips = Directory.GetFiles(Path.GetTempPath(), "zipme_tests_*", SearchOption.TopDirectoryOnly);
            foreach (var f in possibleZips) { try { File.Delete(f); } catch { } }
        }
        catch { /* best-effort cleanup */ }
    }
}