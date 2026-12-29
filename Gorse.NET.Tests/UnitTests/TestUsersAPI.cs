using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Gorse.NET.Models;
using Gorse.NET.Utilities;

namespace Gorse.NET.Tests;

public partial class Tests
{

    [Test]
    public void TestUsers()
    {
        User user = new User
        {
            UserId = "1000",
            Labels = new { gender = "M", occupation = "engineer" },
            Comment = "zhenghaoz",
        };
        var rowAffected = client.InsertUser(user);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(1));
        var resp = client.GetUser("1000");
        Assert.That(resp.UserId, Is.EqualTo(user.UserId));
        Assert.That(JsonSerializer.Serialize(resp.Labels), Is.EqualTo(JsonSerializer.Serialize(user.Labels)));
        Assert.That(resp.Comment, Is.EqualTo(user.Comment));

        user.Labels = new { profile = new { keep = "yes", obsolete = "old" } };
        client.UpdateUser(user.UserId, user);
        resp = client.GetUser(user.UserId);
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(user.Labels), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        user.Labels = new { profile = new { obsolete = (string?)null, @new = "value" } };
        client.UpdateUser(user.UserId, user, mergeLabels: true);
        resp = client.GetUser(user.UserId);
        var expected = new { profile = new { keep = "yes", @new = "value" } };
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(expected), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        var deleteAffect = client.DeleteUser("1000");
        Assert.That(deleteAffect.RowAffected, Is.EqualTo(1));
        try
        {
            resp = client.GetUser("1000");
            Assert.Fail("Expected exception not thrown");
        }
        catch (GorseException ex)
        {
            Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(ex.RequestId, Is.Not.Empty);
            Assert.That(ex.Message, Is.EqualTo("user 1000 not found"));
        }
    }

    [Test]
    public async Task TestUsersAsync()
    {
        User user = new User
        {
            UserId = "1000",
            Labels = new { gender = "M", occupation = "engineer" },
            Comment = "zhenghaoz",
        };
        var rowAffected = await client.InsertUserAsync(user);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(1));
        var resp = await client.GetUserAsync("1000");
        Assert.That(resp.UserId, Is.EqualTo(user.UserId));
        Assert.That(JsonSerializer.Serialize(resp.Labels), Is.EqualTo(JsonSerializer.Serialize(user.Labels)));
        Assert.That(resp.Comment, Is.EqualTo(user.Comment));

        user.Labels = new { profile = new { keep = "yes", obsolete = "old" } };
        await client.UpdateUserAsync(user.UserId, user);
        resp = await client.GetUserAsync(user.UserId);
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(user.Labels), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        user.Labels = new { profile = new { obsolete = (string?)null, @new = "value" } };
        await client.UpdateUserAsync(user.UserId, user, mergeLabels: true);
        resp = await client.GetUserAsync(user.UserId);
        var expected = new { profile = new { keep = "yes", @new = "value" } };
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(expected), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        var deleteAffect = await client.DeleteUserAsync("1000");
        Assert.That(deleteAffect.RowAffected, Is.EqualTo(1));
        try
        {
            resp = await client.GetUserAsync("1000");
            Assert.Fail("Expected exception not thrown");
        }
        catch (GorseException ex)
        {
            Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(ex.RequestId, Is.Not.Empty);
            Assert.That(ex.Message, Is.EqualTo("user 1000 not found"));
        }
    }
}
