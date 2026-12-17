using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeTextEvidence</c> type.</summary>
public class DisputeTextEvidence
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("sentToProcessorAt")]
	public string? SentToProcessorAt { get; set; }

	[JsonProperty("content")]
	public string? Content { get; set; }

	[JsonProperty("category")]
	public string? Category { get; set; }
}
