using System;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.HasKey(member => member.Id);

        builder.Property(member => member.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(member => member.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasMany(member => member.Borrows)
            .WithOne(borrow => borrow.Member)
            .HasForeignKey(borrow => borrow.MemberId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
