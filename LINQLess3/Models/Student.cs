using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQLess3.Models
{
    public class Student
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public int? Age { get; set; }
        //public int GroupId { get; set; } //внешний ключ
        public Group? Group { get; set; } //навигационное свойство
    }
}
