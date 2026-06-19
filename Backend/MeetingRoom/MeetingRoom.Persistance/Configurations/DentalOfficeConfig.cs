using MeetingRoom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Persistance.Configurations
{
    public class DentalOfficeConfig : IEntityTypeConfiguration<BookingRooms>
    {
        public void Configure(EntityTypeBuilder<BookingRooms> builder)
        {
            builder.Property(prop => prop.Name)
            .HasMaxLength(150)
            .IsRequired();
        }
    }
}
