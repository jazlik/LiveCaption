
using LiveCaptions.Domain.Enums;

namespace LiveCaptions.Domain.Entities
{
    public class Session
    {
        public int Id { get; set; }
        public required string Language { get; set; }
        public SessionStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? StoppedAt { get; set; }
        public ICollection<TranscriptSegment> Segments { get; set; } = [];

    }
}