using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using AcademyApp.Context;
using AcademyApp.Services;
var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();
var connectionString = configuration.GetConnectionString("MSSQLConnection");
var options = new DbContextOptionsBuilder<AcademyDbContext>()
    .UseSqlServer(connectionString)
    .Options;
var db = new AcademyDbContext(options);
var subjectService = new SubjectService(db);
while (true)
{
    Console.WriteLine("1 Add Subject");
    Console.WriteLine("2 Show Subjects");
    Console.WriteLine("3 Exit");
    var choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
            Console.Write("Name: ");
            var name = Console.ReadLine();
            Console.Write("Description: ");
            var desc = Console.ReadLine();
            subjectService.AddSubject(name, desc);
            break;

        case "2":

            subjectService.GetAllSubjects();

            break;

        case "3":
            return;
    }
}