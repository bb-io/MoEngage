using Apps.MoEngage.Models.Content;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;

namespace Apps.MoEngage.Services;

public interface IContentService
{
    Task<List<ContentItemResponse>> Search(ContentFilterRequest filter);

    Task<ContentDocument> Download(DownloadContentRequest input);

    Task<UploadedContent> Upload(ContentDocument content, UploadContentRequest input);
}
