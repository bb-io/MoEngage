using Apps.MoEngage.Handlers;
using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.MoEngage.Models.Requests;

public class TagsRequest
{
    [Display("Content type")]
    [StaticDataSource(typeof(TaggableContentTypeDataHandler))]
    public string ContentType { get; set; } = string.Empty;

    [Display("Content ID")]
    [DataSource(typeof(TaggableContentDataHandler))]
    public string ContentId { get; set; } = string.Empty;

    [Display("Tags", Description = "Tag names for email campaigns and tag IDs for content blocks. Use tags that already exist in MoEngage.")]
    [DataSource(typeof(TagDataHandler))]
    public IEnumerable<string> Tags { get; set; } = [];
}
