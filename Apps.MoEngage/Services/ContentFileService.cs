using System.Net.Mime;
using System.Text;
using Apps.MoEngage.Constants;
using Apps.MoEngage.Models.Requests;
using Apps.MoEngage.Models.Responses;
using Apps.MoEngage.Services.Content.Models;
using Apps.MoEngage.Utils;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Utils.Extensions.Files;
using Blackbird.Filters.Constants;
using Blackbird.Filters.Enums;
using Blackbird.Filters.Extensions;
using Blackbird.Filters.Transformations;

namespace Apps.MoEngage.Services;

public class ContentFileService(InvocationContext invocationContext, IFileManagementClient fileManagementClient)
    : Invocable(invocationContext)
{
    public async Task<DownloadContentResponse> Save(ContentDocument content)
    {
        var html = ContentHtmlConverter.ToHtml(content, DashboardUrl);
        var fileName = FileNames.Create(content.Name, content.ContentId!, content.Language);
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));

        return new()
        {
            Content = await fileManagementClient.UploadAsync(stream, MediaTypeNames.Text.Html, fileName)
        };
    }

    public async Task<UploadContentResponse> Upload(
        BaseUploadRequest input, Func<ContentDocument, Task<UploadedContent>> upload)
    {
        if (input.Content is null)
            throw new PluginMisconfigurationException("Please provide a file in 'Content'.");

        var fileStream = await fileManagementClient.DownloadAsync(input.Content);
        var bytes = await fileStream.GetByteData();
        var transformation = Transformation.Load(new MemoryStream(bytes), input.Content.Name, input.Content.ContentType);

        var content = ContentHtmlConverter.FromHtml(GetTranslatedHtml(transformation, bytes));
        if (string.IsNullOrWhiteSpace(content.Body))
            throw new PluginMisconfigurationException("The file has no content to upload.");

        var uploaded = await upload(content);

        return new()
        {
            Content = await SaveUploadedFile(input, transformation, uploaded),
            ContentId = uploaded.Id,
            ContentType = uploaded.ContentType,
            Name = uploaded.Name,
            IsNew = uploaded.IsNew
        };
    }

    private static string GetTranslatedHtml(TransformationLoadResult transformation, byte[] bytes)
    {
        if (!transformation.Success)
            return Encoding.UTF8.GetString(bytes);

        var target = transformation.Target();

        return target.Success
            ? target.Value.ToStream(MetadataHandling.Include).ReadString()
            : throw new PluginMisconfigurationException(
                "The translation could not be read from the file. Use a file made by a 'Download' action.");
    }

    private async Task<FileReference> SaveUploadedFile(
        BaseUploadRequest input, TransformationLoadResult result, UploadedContent uploaded)
    {
        if (!result.Success)
            return input.Content;

        var transformation = result.Value;
        SetTargetReference(transformation, uploaded, input.Locale);

        if (result.WasBilingual)
            return await fileManagementClient.UploadAsync(
                transformation.ToStream(), MediaTypes.Xliff2, transformation.BilingualFileName);

        var target = transformation.Target();
        if (!target.Success)
            return input.Content;

        target.Value.SystemReference = transformation.TargetSystemReference;
        target.Value.Language = transformation.TargetLanguage ?? target.Value.Language;

        return await fileManagementClient.UploadAsync(
            target.Value.ToStream(MetadataHandling.Include),
            target.Value.OriginalMediaType ?? MediaTypeNames.Text.Html,
            target.Value.OriginalName ?? input.Content.Name);
    }

    private void SetTargetReference(Transformation transformation, UploadedContent uploaded, string locale)
    {
        var reference = transformation.TargetSystemReference;
        reference.ContentId = UniqueContentId.Create(uploaded.Id, uploaded.Variation);
        reference.ContentName = uploaded.Name;
        reference.AdminUrl = uploaded.AdminUrl;
        reference.SystemName = SystemInfo.Name;
        reference.SystemRef = DashboardUrl;

        if (locale != SystemInfo.DefaultLocale)
            transformation.TargetLanguage = locale;
    }
}
