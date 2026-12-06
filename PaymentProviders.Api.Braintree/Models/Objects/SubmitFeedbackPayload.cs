using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SubmitFeedbackPayload</c> type.</summary>
public class SubmitFeedbackPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
