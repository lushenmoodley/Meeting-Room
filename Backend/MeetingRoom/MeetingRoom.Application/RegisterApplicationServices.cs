using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookIngList;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Application.Utilities;
using MeetingRoom.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application
{
    public static class RegisterApplicationServices
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddTransient<IMediator, SimpleMediator>();

            services.AddScoped<
                IRequestHandler<CreateBookingRoomCommand, Guid>,
                CreateBookingRoomCommandHandler>();

            services.AddScoped<
                                IRequestHandler<GetBookingDetailsQuery, BookingRoomDto>,
                                GetBookingRoomDetailQueryHandler>();

            services.AddScoped<
                               IRequestHandler<GetMeetingRoomListQuery, List<MeetingRoomListDto>>,
                               GetMeetingRoomListQueryHandler>();

            services.AddScoped<
                                IRequestHandler<CreateBookingCommand, Guid>,
                                CreateBookingCommandHandler>();

            services.AddScoped<
                                IRequestHandler<BookingDetailQuery, BookingDetailDTO>,
                                GetBookingDetailQueryHandler>();

       

            services.AddScoped<
                        IRequestHandler<GetBookingListQuery, List<BookingDetailsListDto>>,
                        GetBookingListQueryHandler>();

            services.AddScoped<
                        IRequestHandler<UpdateBookingRoomCommand, bool>,
                        UpdateBookingRoomCommandHandler>();

            services.AddScoped<
                IRequestHandler<UpdateBookingsCommand, bool>, 
                UpdateBookingsCommandHandler>();

            services.AddScoped<IRequestHandler<DeleteBookingRoomCommand,bool>,
                DeleteBookingRoomCommandHandler>();

            services.AddScoped<IRequestHandler<DeleteBookingCommand, bool>,
                DeleteBookingCommandHandler>();

            return services;
        }
    }
}
