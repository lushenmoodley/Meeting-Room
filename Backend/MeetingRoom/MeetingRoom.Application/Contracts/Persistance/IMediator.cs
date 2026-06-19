using MeetingRoom.Application.Utilities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Application.Contracts.Persistance
{
    public interface IMediator
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request);

    }
}
