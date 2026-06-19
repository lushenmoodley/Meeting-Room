using MeetingRoom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MeetingRoom.Persistance
{
    public class MeetingRoomDBContext:DbContext
    {
        public MeetingRoomDBContext(
        DbContextOptions<MeetingRoomDBContext> options)
        : base(options)
        {
        }

        protected MeetingRoomDBContext()
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MeetingRoomDBContext).Assembly);
        }

        public DbSet<BookingRooms> BookingRooms { get; set; }

        public DbSet<Booking> Booking { get; set; }



    }
}
