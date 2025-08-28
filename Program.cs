using System.IO;
using System.IO.Compression;

namespace Zipme;
class Program
{
    static void Main(string[] args)
    {
        var parseResult = ArgumentParser.Parse(args);

        if (!parseResult.Status.IsSuccess)
        {
            Console.WriteLine(parseResult.Status.ErrorMessage);
            return;
        }

        if (!Directory.Exists(parseResult.Arguments.SourceFolder))
        {
            Console.WriteLine("Error: The source folder does not exist");
            return;
        }

        if (parseResult.Arguments.DestinationFolder != null && !Directory.Exists(parseResult.Arguments.DestinationFolder))
        {
            Console.WriteLine("Error: The destination folder does not exist");
            return;
        }


        var zipResult = Zipper.Zip(parseResult.Arguments);
        if (zipResult.IsSuccess)
        {
            Console.WriteLine($"Folder zipped to {zipResult.Path}");
        }
    }
}
