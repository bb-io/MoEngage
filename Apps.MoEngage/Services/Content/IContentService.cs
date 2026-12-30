using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services.Content.Models;

namespace Apps.MoEngage.Services.Content;

public interface IContentService
{
    Task<List<ContentItemResponse>> SearchContent(SearchContentRequest filter);

    Task<ContentDocument> DownloadContent(DownloadContentRequest input);

    Task<UploadedContent> UploadContent(ContentDocument content, UploadContentRequest input);
}
