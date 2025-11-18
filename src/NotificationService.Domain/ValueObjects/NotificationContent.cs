using NotificationService.Domain.Common;

namespace NotificationService.Domain.ValueObjects;

public class NotificationContent : ValueObject
{
    public string Title { get; private set; }
    public string Body { get; private set; }
    public Dictionary<string, string> Data { get; private set; }

    private NotificationContent() 
    {
        Title = string.Empty;
        Body = string.Empty;
        Data = new Dictionary<string, string>();
    }

    public NotificationContent(string title, string body, Dictionary<string, string>? data = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be empty", nameof(title));
        
        if (string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Body cannot be empty", nameof(body));

        Title = title;
        Body = body;
        Data = data ?? new Dictionary<string, string>();
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Title;
        yield return Body;
        foreach (var item in Data.OrderBy(x => x.Key))
        {
            yield return item.Key;
            yield return item.Value;
        }
    }
}
