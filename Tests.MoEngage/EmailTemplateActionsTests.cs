using Apps.MoEngage.Actions;
using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.MoEngage.Base;

namespace Tests.MoEngage;

[TestClass]
public class EmailTemplateActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchEmailTemplates_WithoutFilters_ReturnsEmailTemplates()
    {
        var actions = new EmailTemplateActions(InvocationContext, FileManager);

        var result = await actions.SearchEmailTemplates(new SearchEmailTemplatesRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Items.Any());
        Assert.AreEqual(result.TotalCount, result.Items.Select(x => x.Id).Distinct().Count());
    }

    [TestMethod]
    public async Task DownloadEmailTemplate_FirstFoundEmailTemplate_ReturnsFile()
    {
        var actions = new EmailTemplateActions(InvocationContext, FileManager);
        var templates = await actions.SearchEmailTemplates(new SearchEmailTemplatesRequest());

        var result = await actions.DownloadEmailTemplate(new DownloadEmailTemplateRequest
        {
            TemplateId = templates.Items.First().Id
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Content.Name.EndsWith(".html"));
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test account.")]
    public async Task UploadEmailTemplate_TranslatedFile_ReturnsUploadedContent()
    {
        var actions = new EmailTemplateActions(InvocationContext, FileManager);

        var result = await actions.UploadEmailTemplate(new UploadEmailTemplateRequest
        {
            Content = new FileReference { Name = "email-template.html", ContentType = "text/html" },
            Locale = "es-ES"
        });

        PrintJsonResult(result);
        Assert.IsFalse(string.IsNullOrEmpty(result.ContentId));
    }
}
