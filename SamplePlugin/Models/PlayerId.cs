namespace SamplePlugin.Models;

public record struct PlayerId(ulong ContentId)
{
    public static readonly PlayerId None = new PlayerId(0);
}