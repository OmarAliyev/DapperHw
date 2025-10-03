using DapperHw.Models;
using DapperHw.Repostories;
using System.Data.SqlClient;

class Program
{
    static async Task Main()
    {
        string connectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Dapper;Integrated Security=True;";
        using var connection = new SqlConnection(connectionString);

        var studentRepo = new DapperGenericRepository<Student>(connection, "Students");
        var groupRepo = new DapperGenericRepository<Group>(connection, "Groups");

        await groupRepo.InsertAsync(new Group { GroupName = "IT grp" });

        await studentRepo.InsertAsync(new Student { Name = "Omar", GroupId = 1 });

        var students = await studentRepo.GetAllAsync();
        foreach (var s in students)
            Console.WriteLine($"{s.Id} - {s.Name} - GroupId:{s.GroupId}");
    }
}
