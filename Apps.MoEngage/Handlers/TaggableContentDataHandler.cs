using Apps.MoEngage.Models.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.MoEngage.Handlers;

public class TaggableContentDataHandler(InvocationContext invocationContext, [ActionParameter] TagsRequest input)
    : ContentDataHandlerBase(invocationContext, input.ContentType);
