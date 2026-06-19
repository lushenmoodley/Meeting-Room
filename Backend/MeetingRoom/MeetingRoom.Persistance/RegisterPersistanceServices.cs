using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Persistance.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MeetingRoom.Persistance.UnitOfWork;

namespace MeetingRoom.Persistance
{
    public static class RegisterPersistanceServices
    {
        public static IServiceCollection AddPersistenceServices(this IServiceCollection services)
        {
            services.AddDbContext<MeetingRoomDBContext>(options =>
            options.UseSqlServer("name=CleanTeethConnectionString"));

            services.AddScoped<IBookingRepository, MeetingRoomRepository>();
            services.AddScoped<IBookingRoomsRepository, BookingRoomsRepository>();
            services.AddScoped<IUnitOfWork,MeetingRoom.Persistance.UnitOfWork.UnitOfWork>();

            return services;
        }
    }
}
