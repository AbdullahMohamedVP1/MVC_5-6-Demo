using MVC_Demo_S04.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC_Demo_S04.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {

            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);

            builder.ToTable(t =>
            t.HasCheckConstraint(
             "PlanDurationCheck",
            "DurationDays between 1 and 365"));
        }
    }
}
