using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_2.Entities;

namespace MVC_2.Configurations
{
    public class TrainerConfiguration:GymUserConfigurations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()").HasColumnName("HireDate");
            base.Configure(builder);
        }   

    }
}
