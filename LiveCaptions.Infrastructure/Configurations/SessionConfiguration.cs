using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LiveCaptions.Domain.Entities;
using LiveCaptions.Domain.Enums;

namespace LiveCaptions.Infrastructure.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(session => session.Language)
                .HasMaxLength(100);
            
            var allowedStatuses = string.Join(", ", Enum.GetNames<SessionStatus>().Select(name => $"'{name}'"));
            builder.ToTable(sessionTable => sessionTable.HasCheckConstraint(
                "CK_Sessions_Status",
                $"[{nameof(Session.Status)}] IN ({allowedStatuses})"
            ));
            builder.Property(session => session.Status)
                .HasConversion<string>()
                .HasMaxLength(50);
        }
    }
}