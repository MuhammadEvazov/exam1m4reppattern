using System;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class BorrowConfiguration : IEntityTypeConfiguration<Borrow>
{
    public void Configure(EntityTypeBuilder<Borrow> builder)
    {
        builder.HasKey(borrow => borrow.Id);

        builder.Property(borrow => borrow.BorrowDate)
            .IsRequired();
        builder.ToTable(borrow =>
        {
            borrow.HasCheckConstraint(
                "CK_Borrow_BorrowDate_ReturnDate",
                "\"BorrowDate\" <= \"ReturnDate\"");
        });

        builder.Property(borrow => borrow.ReturnDate)
            .IsRequired(false);

        builder.HasOne(borrow => borrow.Member)
            .WithMany(member => member.Borrows)
            .HasForeignKey(borrow => borrow.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(borrow => borrow.Book)
            .WithMany(book => book.Borrows)
            .HasForeignKey(borrow => borrow.BookId)
            .OnDelete(DeleteBehavior.Cascade);



    }
}
