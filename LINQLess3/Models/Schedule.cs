using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQLess3.Models
{
    public class Schedule
    {
        public int Id { get; set; }
        public required Subject Subject { get; set; }
        public required Teacher Teacher { get; set; }
        public required Group Group { get; set; }
        public DateTime Date { get; set; }
    }
}
