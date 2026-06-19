using MeetingRoom.Application.Contracts.Persistance;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Persistance.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly MeetingRoomDBContext context;

        public UnitOfWork(MeetingRoomDBContext context)
        {
            this.context = context;
        }

        async Task IUnitOfWork.Commit()
        {
            await context.SaveChangesAsync();
        }

        Task IUnitOfWork.Rollback()
        {
            return Task.CompletedTask;
        }
    }
}
