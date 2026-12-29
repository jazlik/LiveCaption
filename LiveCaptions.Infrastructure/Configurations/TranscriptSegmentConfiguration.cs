using LiveCaptions.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiveCaptions.Infrastructure.Configurations
{
    public class TranscriptSegmentConfiguration : IEntityTypeConfiguration<TranscriptSegment>
    {
        public void Configure(EntityTypeBuilder<TranscriptSegment> builder)
        {
            builder.HasIndex(segment => segment.SessionId);

            builder.HasIndex(segment => new { segment.SessionId, segment.OffsetMs })
                .IncludeProperties(segment => segment.Text);

            // Relations
            builder.HasOne(segment => segment.Session)
                .WithMany(session => session.Segments)
                .HasForeignKey(segment => segment.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}