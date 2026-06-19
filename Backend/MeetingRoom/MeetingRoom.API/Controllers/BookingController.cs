using MeetingRoom.API.Dtos.Booking;
using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Features.MeetingRoom.Commands.Bookings;
using MeetingRoom.Application.Features.MeetingRoom.Commands.MeetingRoom;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookingDetail;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetBookIngList;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetimgRoomList;
using MeetingRoom.Application.Features.MeetingRoom.Queries.GetMeetingRoomDetail;
using MeetingRoom.Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MeetingRoom.API.Controllers
{
    [Route("api/booking")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CreateBookingDto dto)
        {
            var command = new CreateBookingCommand
            {
                MeetingRoomId=dto.MeetingRoomId,
                Title=dto.Title,
                StartTime=dto.StartTime,
                EndTime=dto.EndTime,
            };

            var id = await _mediator.Send(command);

            return Ok(id);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BookingRoomDto>> Get(Guid id)
        {
            var query = new BookingDetailQuery
            {
                Id = id
            };

            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<List<BookingDetailsListDto>>> Get()
        {
            var query = new GetBookingListQuery();
            var result = await _mediator.Send(query);
            return result;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, UpdateBookingsCommand updateBookingsCommand)
        {
            var command = new UpdateBookingsCommand
            {
                Id=id,
                MeetingRoomId = updateBookingsCommand.MeetingRoomId,
                Title=updateBookingsCommand.Title,
                StartTime= updateBookingsCommand.StartTime,
                EndTime=updateBookingsCommand.EndTime,
                BookingStatus=updateBookingsCommand.BookingStatus,
            };

            await _mediator.Send(command);

            return NoContent();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var command = new DeleteBookingCommand { Id = id };
            await _mediator.Send(command);
            return NoContent();
        }
    }
}
