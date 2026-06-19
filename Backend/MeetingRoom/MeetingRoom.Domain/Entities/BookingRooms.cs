using MeetingRoom.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace MeetingRoom.Domain.Entities
{
    public class BookingRooms
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = null!;

        public int Capacity { get; private set; }

        public ICollection<Booking> Appointments { get; private set; }
            = new List<Booking>();

        public BookingRooms(Guid id, string name, int capacity)
        {
            Id = id;
            Name = name;
            Capacity = capacity;
        }

        public BookingRooms(string name, int capacity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new BusinessRuleException("Room name is required");

            if (capacity <= 0)
                throw new BusinessRuleException("Capacity must be greater than zero");

            Id = Guid.CreateVersion7();
            EnforceNameBusinessRules(name);
            Name = name;
            Capacity = capacity;
        }

        public void UpdateName(string name,int Capacity)
        {
            EnforceNameBusinessRules(name);
            Name=name;
            Capacity = Capacity;
        }
    
      
        private void EnforceNameBusinessRules(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new BusinessRuleException($"Then {nameof(name)} is required");
            }

        }

    }
}
