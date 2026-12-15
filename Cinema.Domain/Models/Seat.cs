using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Domain.Models
{
	public class Seat
	{
		public int Id { get; set; }
		public string SeatNumber { get; set; }
		public bool IsAvailable { get; set; }
		public bool IsVIP { get; set; }
		public override string? ToString()
		{
			return $"{Id}|{SeatNumber}|{IsAvailable}";
		}
	}
}
