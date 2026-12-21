using System.Text.Json;
using Gorse.NET.Models;

namespace Gorse.NET.Tests;

public partial class Tests
{
    [Test]
    public void TestFeedback()
    {
        var feedbacks = new Feedback[]
        {
            new Feedback
            {
                FeedbackType = "watch",
                UserId = "2000",
                ItemId = "1",
                Value = 1.0,
                Timestamp = DateTime.UtcNow.ToString("o"),
            },
            new Feedback
            {
                FeedbackType = "watch",
                UserId = "2000",
                ItemId = "1060",
                Value = 2.0,
                Labels = new { device = "smartphone" },
                Timestamp = DateTime.UtcNow.ToString("o"),
            },
            new Feedback
            {
                FeedbackType = "watch",
                UserId = "2000",
                ItemId = "11",
                Value = 3.0,
                Timestamp = DateTime.UtcNow.ToString("o"),
            },
        };
        foreach (var fb in feedbacks)
        {
            client.DeleteUserItemFeedbacksWithFeedbackType(fb.UserId, fb.ItemId, fb.FeedbackType);
        }
        var rowAffected = client.InsertFeedback(feedbacks);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(3));

        var stored = client.GetUserItemFeedbacksWithFeedbackType("2000", "1060", "watch");
        Assert.That(JsonSerializer.Serialize(stored.Labels), Is.EqualTo(JsonSerializer.Serialize(feedbacks[1].Labels)));
    }

    [Test]
    public async Task TestFeedbackAsync()
    {
        var feedbacks = new Feedback[]
        {
            new Feedback
            {
                FeedbackType = "watch",
                UserId = "2000",
                ItemId = "1",
                Value = 1.0,
                Timestamp = DateTime.UtcNow.ToString("o"),
            },
            new Feedback
            {
                FeedbackType = "watch",
                UserId = "2000",
                ItemId = "1060",
                Value = 2.0,
                Labels = new { device = "smartphone" },
                Timestamp = DateTime.UtcNow.ToString("o"),
            },
            new Feedback
            {
                FeedbackType = "watch",
                UserId = "2000",
                ItemId = "11",
                Value = 3.0,
                Timestamp = DateTime.UtcNow.ToString("o"),
            },
        };
        foreach (var fb in feedbacks)
        {
            await client.DeleteUserItemFeedbacksWithFeedbackTypeAsync(fb.UserId, fb.ItemId, fb.FeedbackType);
        }
        var rowAffected = await client.InsertFeedbackAsync(feedbacks);
        Assert.That(rowAffected.RowAffected, Is.EqualTo(3));

        var stored = await client.GetUserItemFeedbacksWithFeedbackTypeAsync("2000", "1060", "watch");
        Assert.That(JsonSerializer.Serialize(stored.Labels), Is.EqualTo(JsonSerializer.Serialize(feedbacks[1].Labels)));
    }
}
