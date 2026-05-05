using System.Runtime.Serialization;
using DecisionsFramework.ServiceLayer.Utilities;
using CodeHollow.FeedReader;

namespace Decisions.RssFeed.Steps;

[AutoRegisterNativeType]
[DataContract]
public class RssFeedItem
{
    [DataMember]
    public string? Title { get; set; }

    [DataMember]
    public string? Link { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public string? Content { get; set; }

    [DataMember]
    public DateTime? PublishingDate { get; set; }

    [DataMember]
    public string? Author { get; set; }

    [DataMember]
    public string[]? Categories { get; set; }

    [DataMember]
    public string? Id { get; set; }

    public RssFeedItem() { }

    public RssFeedItem(FeedItem item)
    {
        Title = item.Title;
        Link = item.Link;
        Description = item.Description;
        Content = item.Content;
        PublishingDate = item.PublishingDate;
        Author = item.Author;
        Categories = item.Categories?.ToArray();
        Id = item.Id;
    }
}
