using MeetingRoom.Application.Contracts.Repository;
using MeetingRoom.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Persistance.Repository
{
    public class MeetingRoomRepository:Repository<Booking>, IBookingRepository
    {
        public MeetingRoomRepository(MeetingRoomDBContext context): 
            base(context)
        {
                
        }
    }
}
