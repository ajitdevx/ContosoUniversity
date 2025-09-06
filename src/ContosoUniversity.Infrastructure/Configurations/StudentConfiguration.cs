using ContosoUniversity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContosoUniversity.Infrastructure.Configurations
{
    internal class StudentConfiguration : IEntityTypeConfiguration<StudentEntity>
    {
        public void Configure(EntityTypeBuilder<StudentEntity> builder)
        {
            builder.ToTable("tbl_student");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.LastName)
                .IsRequired()
                .HasColumnType("varchar(100)");

            builder.Property(x => x.FirstMidName)
               .IsRequired()
               .HasColumnType("varchar(100)");
        }
    }
}
