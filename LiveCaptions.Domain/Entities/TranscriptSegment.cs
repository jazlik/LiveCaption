
namespace LiveCaptions.Domain.Entities
{
    public class TranscriptSegment
    {
        public int Id { get; set; }
        public int SessionId { get; set; }
        public Session Session { get; set; } = null!;
        public int OffsetMs { get; set; }
        public int DurationMs { get; set; }
        public required string Text { get; set; }
    }
}