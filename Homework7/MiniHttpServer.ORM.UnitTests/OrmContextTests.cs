using Microsoft.Data.SqlClient;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHttpServer.ORM;
using MiniHttpServer.Models;

namespace MiniHttpServer.ORM.UnitTests;

[TestClass]
public class OrmTests
{
    private const string Table = "Users";

    private static readonly string ConnectionString =
        Environment.GetEnvironmentVariable("ORM_TEST_CONNECTION")
        ?? "Server=localhost,1433;Database=OrisDb;User Id=sa;Password=*Sveta22052006*;Encrypt=True;TrustServerCertificate=True;";

    private OrmContext _orm = null!;

    [TestInitialize]
    public async Task Setup()
    {
        _orm = new OrmContext(ConnectionString);
        await Exec("DELETE FROM Users; DBCC CHECKIDENT ('Users', RESEED, 0);");
    }

    [TestMethod]
    public async Task Insert_And_GetAll_ShouldWork()
    {
        var newUser = new User { Name = "TestUser", Email = "test@test.com", Age = 25 };

        int rowsInserted = await _orm.InsertAsync(Table, newUser);
        var users = await _orm.GetAllAsync<User>(Table);

        Assert.AreEqual(1, rowsInserted, "Должна добавиться 1 строка");
        Assert.AreEqual(1, users.Count, "В таблице должен быть ровно 1 пользователь");
        Assert.AreEqual("TestUser", users[0].Name, "Имя не совпадает");
        Assert.AreEqual("test@test.com", users[0].Email, "Email не совпадает");
        Assert.AreEqual(25, users[0].Age, "Возраст не совпадает");
        Assert.IsTrue(users[0].Id > 0, "Id должен быть больше 0");
    }

    [TestMethod]
    public async Task Update_ShouldModifyExistingUser()
    {
        var user = new User { Name = "OldName", Email = "old@test.com", Age = 20 };
        await _orm.InsertAsync(Table, user);

        var insertedUser = (await _orm.GetAllAsync<User>(Table))[0];
        int id = insertedUser.Id;

        user.Id = id;
        user.Name = "NewName";
        user.Age = 30;

        int rowsAffected = await _orm.UpdateAsync(Table, id, user);
        var updatedUser = (await _orm.GetAllAsync<User>(Table))[0];

        Assert.AreEqual(1, rowsAffected, "Должна обновиться 1 строка");
        Assert.AreEqual(id, updatedUser.Id, "Id не должен меняться");
        Assert.AreEqual("NewName", updatedUser.Name, "Имя не обновилось");
        Assert.AreEqual(30, updatedUser.Age, "Возраст не обновился");
        Assert.AreEqual("old@test.com", updatedUser.Email, "Email не должен меняться");
    }

    [TestMethod]
    public async Task Delete_ShouldRemoveUser()
    {
        var user = new User { Name = "ToDelete", Email = "del@test.com", Age = 99 };
        await _orm.InsertAsync(Table, user);

        var insertedUser = (await _orm.GetAllAsync<User>(Table))[0];

        int rowsAffected = await _orm.DeleteAsync(Table, insertedUser.Id);
        var users = await _orm.GetAllAsync<User>(Table);

        Assert.AreEqual(1, rowsAffected, "Должна удалиться 1 строка");
        Assert.AreEqual(0, users.Count, "В таблице не должно остаться пользователей");
    }

    private static async Task Exec(string sql)
    {
        await using var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
