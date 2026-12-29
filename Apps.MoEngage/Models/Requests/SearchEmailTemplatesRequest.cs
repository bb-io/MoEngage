using Apps.MoEngage.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.MoEngage.Models.Requests;

public class SearchEmailTemplatesRequest : BaseSearchRequest
{
    [Display("Editor", Description = "Only return templates made in this editor.")]
    [StaticDataSource(typeof(EmailEditorDataHandler))]
    public string? Editor { get; set; }

    [Display("Include archived", Description = "Off by default.")]
    public bool? IncludeArchived { get; set; }
}
