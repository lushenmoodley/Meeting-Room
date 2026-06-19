using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Contracts.Persistance
{
    public interface IUnitOfWork
    {
        Task Commit();
        Task Rollback();
    }
}
