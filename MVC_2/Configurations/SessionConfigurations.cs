using MVC_2.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace MVC_2.Configurations
{
    public class SessionConfigurations: IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            // Configuration logic for the Session entity
            builder.Property(x => x.StartDate).HasDefaultValueSql("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityConstraint", "Capacity between 1 AND 25");
                t.HasCheckConstraint("Session_StartEndCheck", "EndDate > StartDate");
            });
            builder.HasOne(s => s.Trainer)
                   .WithMany(t => t.Sessions)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
