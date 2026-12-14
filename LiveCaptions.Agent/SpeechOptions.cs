public sealed class SpeechOptions
{
    public const string SectionName = "AzureSpeech";
    public string SpeechKey { get; init; } = "";
    public string Region { get; init; } = "";
    public string InputDeviceId { get; init; } = "";
}