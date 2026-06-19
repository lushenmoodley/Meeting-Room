using MeetingRoom.API.Dtos.BookingRooms;
using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Features.MeetingRoom.Commands;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoom.API.Controllers
{
    [Route("api/bookingroom")]
    [ApiController]
    public class BookingRoomController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingRoomController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateBookingRoomDto dto)
        {
            var command = new CreateBookingRoomCommand
            {
                Name = dto.Name,
                Capacity = dto.Capacity
            };

            var id = await _mediator.Send(command);

            return Ok(id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingRoomDto>> Get(Guid id)
        {
            var query = new GetBookingDetailsQuery
            {
                Id = id
            };

            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<MeetingRoomListDto>>> Get()
        {
            var query = new GetMeetingRoomListQuery();
            var result= await _mediator.Send(query);
            return result;
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id,UpdateBookingRoomCommand updateBookingRoomCommand)
        {
            var command = new UpdateBookingRoomCommand
            {
                Id = id,
                Name = updateBookingRoomCommand.Name,
                Capacity = updateBookingRoomCommand.Capacity
            };

            await _mediator.Send(command);
            return NoContent();           
        
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteBookingRoomCommand { Id = id };
            await _mediator.Send(command);
            return NoContent();
        }
    }
}