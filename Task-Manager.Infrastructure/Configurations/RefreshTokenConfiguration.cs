using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using Task_Manager.Core.Model;
using Task_Manager.Infrastructure.Entity;

namespace Task_Manager.Infrastructure.Configurations
{
    internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Token).IsRequired().HasMaxLength(200);
            builder.HasIndex(r => r.Token).IsUnique();
            builder.HasOne<UserEntity>().WithMany().HasForeignKey(r => r.UserId);
        }
    }
}
