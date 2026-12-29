namespace Apps.MoEngage.Services;

public interface ITaggableContentService : IContentService
{
    Task<List<string>> GetTags(string contentId);

    Task SetTags(string contentId, List<string> tags);
}
