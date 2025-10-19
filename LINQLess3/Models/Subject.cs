using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQLess3.Models
{
    public class Subject
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public List<Teacher> Teachers { get; set; } = new();
    }
}
