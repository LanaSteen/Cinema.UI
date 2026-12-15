using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Domain.Models
{
	public class Ticket
	{
		public int Id { get; set; }
		public int EventId { get; set; }
		public int UserId { get; set; }
		public DateTime PurchaseDate { get; set; }
		public decimal Price { get; set; }
		public Seat Seat { get; set; }
		public override string? ToString()
		{
			return $"{Id}|{EventId}|{UserId}|{PurchaseDate}|{Price}|{Seat.Id}";
		}
	}
}
