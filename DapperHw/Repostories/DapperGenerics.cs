using Dapper;
using DapperHw.Models;
using DapperHw.Repostories.IRepostories;
using System.Data;

namespace DapperHw.Repostories;

public class DapperGenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly IDbConnection _connection;
    private readonly string _tableName;

    public DapperGenericRepository(IDbConnection connection, string tableName)
    {
        _connection = connection;
        _tableName = tableName;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        var sql = $"SELECT * FROM {_tableName}";
        return await _connection.QueryAsync<T>(sql);
    }

    public async Task<T> GetByIdAsync(int id)
    {
        var sql = $"SELECT * FROM {_tableName} WHERE Id = @Id";
        return await _connection.QueryFirstOrDefaultAsync<T>(sql, new { Id = id });
    }

    public async Task<int> InsertAsync(T entity)
    {
        var sql = entity switch
        {
            Student => "INSERT INTO Students (Name, GroupId) VALUES (@Name, @GroupId)",
            Group => "INSERT INTO Groups (GroupName) VALUES (@GroupName)",
            _ => throw new System.NotImplementedException()
        };

        return await _connection.ExecuteAsync(sql, entity);
    }

    public async Task<int> UpdateAsync(T entity)
    {
        var sql = entity switch
        {
            Student => "UPDATE Students SET Name = @Name, GroupId = @GroupId WHERE Id = @Id",
            Group => "UPDATE Groups SET GroupName = @GroupName WHERE Id = @Id",
            _ => throw new System.NotImplementedException()
        };

        return await _connection.ExecuteAsync(sql, entity);
    }

    public async Task<int> DeleteAsync(int id)
    {
        var sql = $"DELETE FROM {_tableName} WHERE Id = @Id";
        return await _connection.ExecuteAsync(sql, new { Id = id });
    }
}