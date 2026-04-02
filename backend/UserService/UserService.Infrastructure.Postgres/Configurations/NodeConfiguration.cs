using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserService.Domain;

namespace UserService.Infrastructure.Postgres.Configurations;

internal class NodeConfiguration : IEntityTypeConfiguration<Node>
{
    public void Configure(EntityTypeBuilder<Node> builder)
    {
        builder.ToTable("nodes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Property(x => x.TreeId)
            .HasColumnName("tree_id");

        builder.Property(x => x.ParentNodeId)
            .HasColumnName("parent_node_id");

        builder.Property(x => x.Name)
            .HasColumnName("name");

        builder.HasMany(x => x.Children)
            .WithOne()
            .HasForeignKey(x => x.ParentNodeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}