using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Domain.Models
{
	public class Event
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public DateTime Date { get; set; }
		public string HallId { get; set; }
		public override string? ToString()
		{
			return $"{Id}|{Name}|{Date}|{HallId}";
		}
	}
}
