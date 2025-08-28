using System;
using Xunit;
using Zipme;

namespace Zipme.Tests;

public class ArgumentParserTests
{
    [Fact]
    public void Parse_NoArgs_ReturnsError()
    {
        var result = ArgumentParser.Parse(Array.Empty<string>());
        Assert.False(result.Status.IsSuccess);
        Assert.Contains("No arguments", result.Status.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_MissingValueForSource_ReturnsError()
    {
        var args = new[] { "--source" };
        var result = ArgumentParser.Parse(args);
        Assert.False(result.Status.IsSuccess);
        Assert.Contains("Missing value for --source", result.Status.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_DuplicateSourceFlags_ReturnsError()
    {
        var args = new[] { "--source", "A", "--source", "B" };
        var result = ArgumentParser.Parse(args);
        Assert.False(result.Status.IsSuccess);
        Assert.Contains("Multiple", result.Status.ErrorMessage, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Parse_ValidSourceAndDest_ReturnsArguments()
    {
        var src = @"C:\some\source";
        var dst = @"D:\some\dest";
        var args = new[] { "--source", src, "--dest", dst };
        var result = ArgumentParser.Parse(args);
        Assert.True(result.Status.IsSuccess);
        Assert.Equal(src, result.Arguments.SourceFolder);
        Assert.Equal(dst, result.Arguments.DestinationFolder);
    }
}