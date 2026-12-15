using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Domain.Models
{
	public class Hall
	{
		public int Id { get; set; }
		public string Name { get; set; }
		public int Capacity { get; set; }
		public List<Seat> Seats { get; set; }
		public override string? ToString()
		{
			return $"{Id}|{Name}|{Capacity}";
		}
	}
}
