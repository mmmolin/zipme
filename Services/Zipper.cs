namespace Zipme;

using System;
using System.IO;
using System.IO.Compression;
using Zipme.Models;

public static class Zipper
{
    public static ZipResult Zip(Arguments arguments)
    {
        var sourceFolder = arguments.SourceFolder!;
        var zipFileName = Path.GetFileName(sourceFolder.TrimEnd(Path.DirectorySeparatorChar) + "-" + DateTime.Now.ToString("yyyyMMdd") + ".zip");
        var zipPath = arguments.DestinationFolder != null ?
            Path.Combine(arguments.DestinationFolder!, zipFileName) :
            sourceFolder.TrimEnd(Path.DirectorySeparatorChar) + ".zip";

        try
        {
            if (File.Exists(zipPath))
            {
                File.Delete(zipPath);
            }

            ZipFile.CreateFromDirectory(sourceFolder, zipPath);
            return new ZipResult{IsSuccess = true, Path = zipPath};
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error while zipping: {ex.Message}");
            return new ZipResult{IsSuccess = false, Path = string.Empty};
        }
    }
}