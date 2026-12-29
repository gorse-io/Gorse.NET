using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;
using Gorse.NET.Models;
using Gorse.NET.Utilities;

namespace Gorse.NET.Tests;

public partial class Tests
{
    [Test]
    public void TestItems()
    {
        var searchResult = client.SearchItems("Toy Story", 3);
        Assert.That(searchResult.Items, Is.Not.Empty);
        Assert.That(searchResult.Items[0].Comment, Is.EqualTo("Toy Story (1995)"));

        var item = new Item
        {
            ItemId = "2000",
            IsHidden = true,
            Labels = new Dictionary<string, object>
            {
                { "embedding", new List<double> { 0.1, 0.2, 0.3 } }
            },
            Categories = new[] { "Comedy", "Animation" },
            TimeStamp = DateTime.UtcNow,
            Comment = "Minions (2015)",
        };
        var rowAffected = client.InsertItem(item);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(1));
        var resp = client.GetItem("2000");
        Assert.That(resp.ItemId, Is.EqualTo(item.ItemId));
        Assert.That(resp.IsHidden, Is.EqualTo(item.IsHidden));
        Assert.That(JsonSerializer.Serialize(resp.Labels), Is.EqualTo(JsonSerializer.Serialize(item.Labels)));
        Assert.That(resp.Categories, Is.EqualTo(item.Categories));
        Assert.That(resp.Comment, Is.EqualTo(item.Comment));

        item.Labels = new { profile = new { keep = "yes", obsolete = "old" } };
        client.UpdateItem(item.ItemId, item);
        resp = client.GetItem(item.ItemId);
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(item.Labels), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        item.Labels = new { profile = new { obsolete = (string?)null, @new = "value" } };
        client.UpdateItem(item.ItemId, item, mergeLabels: true);
        resp = client.GetItem(item.ItemId);
        var expected = new { profile = new { keep = "yes", @new = "value" } };
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(expected), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        var deleteAffect = client.DeleteItem("2000");
        Assert.That(deleteAffect.RowAffected, Is.EqualTo(1));
        try
        {
            resp = client.GetItem("2000");
            Assert.Fail("Expected exception not thrown");
        }
        catch (GorseException ex)
        {
            Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(ex.RequestId, Is.Not.Empty);
            Assert.That(ex.Message, Is.EqualTo("item 2000 not found"));
        }
    }

    [Test]
    public async Task TestItemsAsync()
    {
        var searchResult = await client.SearchItemsAsync("Toy Story", 3);
        Assert.That(searchResult.Items, Is.Not.Empty);
        Assert.That(searchResult.Items[0].Comment, Is.EqualTo("Toy Story (1995)"));

        var item = new Item
        {
            ItemId = "2000",
            IsHidden = true,
            Labels = new Dictionary<string, object>
            {
                { "embedding", new List<double> { 0.1, 0.2, 0.3 } }
            },
            Categories = new[] { "Comedy", "Animation" },
            TimeStamp = DateTime.UtcNow,
            Comment = "Minions (2015)",
        };
        var rowAffected = await client.InsertItemAsync(item);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(1));
        var resp = await client.GetItemAsync("2000");
        Assert.That(resp.ItemId, Is.EqualTo(item.ItemId));
        Assert.That(resp.IsHidden, Is.EqualTo(item.IsHidden));
        Assert.That(JsonSerializer.Serialize(resp.Labels), Is.EqualTo(JsonSerializer.Serialize(item.Labels)));
        Assert.That(resp.Categories, Is.EqualTo(item.Categories));
        Assert.That(resp.Comment, Is.EqualTo(item.Comment));

        item.Labels = new { profile = new { keep = "yes", obsolete = "old" } };
        await client.UpdateItemAsync(item.ItemId, item);
        resp = await client.GetItemAsync(item.ItemId);
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(item.Labels), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        item.Labels = new { profile = new { obsolete = (string?)null, @new = "value" } };
        await client.UpdateItemAsync(item.ItemId, item, mergeLabels: true);
        resp = await client.GetItemAsync(item.ItemId);
        var expected = new { profile = new { keep = "yes", @new = "value" } };
        Assert.That(JsonNode.DeepEquals(JsonSerializer.SerializeToNode(expected), JsonSerializer.SerializeToNode(resp.Labels)), Is.True);

        var deleteAffect = await client.DeleteItemAsync("2000");
        Assert.That(deleteAffect.RowAffected, Is.EqualTo(1));
        try
        {
            resp = await client.GetItemAsync("2000");
            Assert.Fail("Expected exception not thrown");
        }
        catch (GorseException ex)
        {
            Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(ex.RequestId, Is.Not.Empty);
            Assert.That(ex.Message, Is.EqualTo("item 2000 not found"));
        }
    }
}
