using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class UploadContentDataHandler(InvocationContext invocationContext, [ActionParameter] UploadContentRequest input)
    : BaseContentDataHandler(invocationContext, input.ContentType);
