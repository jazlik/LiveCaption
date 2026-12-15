using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: true)
    .AddUserSecrets<Program>()
    .Build();

var speechOptions = configuration.GetSection(SpeechOptions.SectionName).Get<SpeechOptions>()
    ?? throw new InvalidOperationException("Missing AzureSpeech section");

if (string.IsNullOrWhiteSpace(speechOptions.SpeechKey) || string.IsNullOrWhiteSpace(speechOptions.Region))
    throw new InvalidOperationException("Missing speech credentials!");

var language = args.Length > 0 ? args[0] : "de-DE";

// Set configuration for Azure Speech
var speechConfig = SpeechConfig.FromSubscription(speechOptions.SpeechKey, speechOptions.Region);
speechConfig.SpeechRecognitionLanguage = language;

var useDefaultInput = string.IsNullOrWhiteSpace(speechOptions.InputDeviceId);
var inputDevice = useDefaultInput ? "default input" : speechOptions.InputDeviceId;

using var audioConfig = useDefaultInput
    ? AudioConfig.FromDefaultMicrophoneInput()
    : AudioConfig.FromMicrophoneInput(speechOptions.InputDeviceId);

using var recognizer = new SpeechRecognizer(speechConfig, audioConfig);

// Recognizing
recognizer.Recognizing += (_, e) => Console.Write($"\r\x1b[2K{e.Result.Text}");

// Recognized
recognizer.Recognized += (_, e) =>
{
    if (e.Result.Reason == ResultReason.RecognizedSpeech)
        Console.WriteLine($"\r\x1b[2K{e.Result.Text}");
};

recognizer.Canceled += (_, e) =>
{
    if (e.Reason == CancellationReason.Error)
        Console.Error.WriteLine($"\nSpeech error {e.ErrorCode}: {e.ErrorDetails}");
};

await recognizer.StartContinuousRecognitionAsync();
Console.WriteLine($"Listening from {inputDevice} in {language}... press Enter to stop.");

Console.ReadLine();

await recognizer.StopContinuousRecognitionAsync();