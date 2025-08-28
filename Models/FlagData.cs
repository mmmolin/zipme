namespace Zipme.Models;

public class FlagData
{
    public FlagData()
    {
        SourceIndex = -1;
        DestinationIndex = -1;
    }

    public int SourceIndex { get; set; }
    public int SourceCount { get; set; }
    public int DestinationIndex { get; set; }
    public int DestinationCount { get; set; }
}