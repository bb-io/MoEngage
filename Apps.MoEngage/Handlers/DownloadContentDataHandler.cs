using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class DownloadContentDataHandler(InvocationContext invocationContext, [ActionParameter] DownloadContentRequest input)
    : BaseContentDataHandler(invocationContext, input.ContentType);
