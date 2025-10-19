using LINQLess3;
using LINQLess3.Models;
using Microsoft.EntityFrameworkCore;



using (var context = new AppDbContext())
{
    context.Database.EnsureDeleted();
    context.Database.EnsureCreated();
    var group1 = new Group()
    {
        Name = "Ис-2513"
    };

    var group2 = new Group()
    {
        Name = "Ис-2512"
    };

    var student1 = new Student()
    {
        Name = "Иван",
        Surname = "Иванов",
        Age = 18,
        Group = group1
    };

    var student2 = new Student()
    {
        Name = "Петр",
        Surname = "Петров",
        Age = 19,
        Group = group1
    };
    var student3 = new Student()
    {
        Name = "Олег",
        Surname = "Олегов",
        Age = 20,
        Group = group2
    };

    var student4 = new Student()
    {
        Name = "Гой",
        Surname = "Гоев",
        Age = 21,
        Group = group2
    };
    context.Students.AddRange(student1, student2, student3, student4);
    context.SaveChanges();

    var subject1 = new Subject()
    {
        Name = "C++"

    };

    var subject2 = new Subject()
    {
        Name = "C#"

    };

    var teacher1 = new Teacher()
    {
        Name = "Дамир",
        Subjects = new() { subject1, subject2 }
    };

    var teacher2 = new Teacher()
    {
        Name = "Николай",
        Subjects = new() { subject2 }
    };

    var schedule1 = new Schedule()
    {
        Group = group1,
        Subject = subject1,
        Teacher = teacher1,
        Date = DateTime.UtcNow,
    };

    var schedule2 = new Schedule()
    {
        Group = group2,
        Subject = subject2,
        Teacher = teacher2,
        Date = DateTime.UtcNow,
    };
    context.Schedules.AddRange(schedule1, schedule2);
    context.SaveChanges();
}

using (var context = new AppDbContext())
{
    //явная загрузка
    //var schedules = context.Schedules.ToList();
    
    ////foreach (var item in schedules)
    ////{
    ////    context.Entry(item).Reference(x => x.Group).Load();
    ////}
    //foreach (var item in schedules)
    //{
    //    context.Entry(item).Reference(x => x.Group).Load();
    //    context.Entry(item).Reference(x => x.Subject).Load();
    //    context.Entry(item).Reference(x => x.Teacher).Load();
    //    Console.WriteLine($"{item.Date} {item.Group?.Name} {item.Subject?.Name} {item.Teacher?.Name}");
    //}

    //жадная загрузка
    var schedules = context.Schedules
        .Include(x => x.Group)
            .ThenInclude(x => x.Students)
        .Include(x => x.Subject)
        .Include(x => x.Teacher);

    foreach(var item in schedules)
    {
        Console.WriteLine($"{item.Date} {item.Group?.Name} {item.Subject?.Name} {item.Teacher?.Name}");
        foreach (var student in item.Group?.Students ?? new())
        {
            Console.WriteLine($"\t{student.Name} {student.Surname} {student.Age}");
        }
    }
}