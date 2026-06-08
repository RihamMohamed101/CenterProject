using DAL.DomainModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;


namespace DAL.Data.Configuration
{
    internal class GroupConfiguration : IEntityTypeConfiguration<Groupp>
    {
        public void Configure(EntityTypeBuilder<Groupp> builder)
        {
            //fluent api

            builder.Property(g => g.Name)
                    .IsRequired()
                    .HasMaxLength(100);



        }
    }
}
