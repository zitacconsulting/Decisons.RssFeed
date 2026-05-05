using System.Runtime.Serialization;
using DecisionsFramework.ServiceLayer.Utilities;
using CodeHollow.FeedReader;

namespace Decisions.RssFeed.Steps;

[AutoRegisterNativeType]
[DataContract]
public class RssFeedInfo
{
    [DataMember]
    public string? Title { get; set; }

    [DataMember]
    public string? Link { get; set; }

    [DataMember]
    public string? Description { get; set; }

    [DataMember]
    public string? Language { get; set; }

    [DataMember]
    public DateTime? LastUpdated { get; set; }

    [DataMember]
    public string? ImageUrl { get; set; }

    [DataMember]
    public string? FeedType { get; set; }

    public RssFeedInfo() { }

    public RssFeedInfo(Feed feed)
    {
        Title = feed.Title;
        Link = feed.Link;
        Description = feed.Description;
        Language = feed.Language;
        LastUpdated = feed.LastUpdatedDate;
        ImageUrl = feed.ImageUrl;
        FeedType = feed.Type.ToString();
    }
}
