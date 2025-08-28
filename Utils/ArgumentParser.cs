namespace Zipme;

using System;
using Zipme.Models;

public static class ArgumentParser
{
    public static ParseResult Parse(string[] args)
    {
        var result = new ParseResult();
        result.Arguments = new Arguments();

        if (args == null || args.Length == 0)
        {
            result.Status = new ParseStatus { IsSuccess = false, ErrorMessage = "Error: No arguments provided." };
            return result;
        }

        var flagData = GetFlagData(args);

        if (flagData.SourceCount == 0)
        {
            result.Status = new ParseStatus { IsSuccess = false, ErrorMessage = "Error: Missing required --source/-s flag." };
            return result;
        }
        else if (flagData.SourceCount > 1)
        {
            result.Status = new ParseStatus { IsSuccess = false, ErrorMessage = "Error: Multiple --source/-s flags." };
            return result;
        }

        var sourceFlagIndex = GetUrlIndex(args, flagData.SourceIndex);
        if (sourceFlagIndex == -1)
        {
            result.Status = new ParseStatus { IsSuccess = false, ErrorMessage = "Error: Missing value for --source. Provide folder path after flag." };
            return result;
        }

        result.Arguments.SourceFolder = args[sourceFlagIndex];

        if (flagData.DestinationCount == 0)
        {
            result.Status = new ParseStatus { IsSuccess = true, ErrorMessage = string.Empty };
            return result;
        }
        else if (flagData.DestinationCount > 1)
        {
            result.Status = new ParseStatus { IsSuccess = false, ErrorMessage = "Error: Multiple --dest/-d flags" };
            return result;
        }

        var destFlagIndex = GetUrlIndex(args, flagData.DestinationIndex);
        if (destFlagIndex == -1)
        {
            result.Status = new ParseStatus { IsSuccess = false, ErrorMessage = "Error: Missing value for --dest. Provide folder path after flag." };
            return result;
        }

        result.Arguments.DestinationFolder = args[destFlagIndex];
        result.Status = new ParseStatus { IsSuccess = true, ErrorMessage = string.Empty };
        return result;
    }

    private static FlagData GetFlagData(string[] args)
    {
        var flagData = new FlagData();

        for (int i = 0; i < args.Length; i++)
        {
            if (string.Equals(args[i], "--source", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(args[i], "-s", StringComparison.OrdinalIgnoreCase))
            {
                flagData.SourceIndex = i;
                flagData.SourceCount += 1;
            }
            else if (string.Equals(args[i], "--dest", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(args[i], "-d", StringComparison.OrdinalIgnoreCase))
            {
                flagData.DestinationIndex = i;
                flagData.DestinationCount += 1;
            }
        }

        return flagData;
    }

    private static int GetUrlIndex(string[] args, int flagIndex)
    {
        var isValidIndex = flagIndex >= 0 && flagIndex + 1 < args.Length;
        if (!isValidIndex)
        {
            return -1;
        }
        else if (args[flagIndex + 1].StartsWith('-'))
        {
            return -1;
        }

        return flagIndex + 1;
    }
}