using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQLess3.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public List<Subject> Subjects { get; set; } = new();
    }
}
