using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeFileEvidence</c> type.</summary>
public class DisputeFileEvidence
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("sentToProcessorAt")]
	public string? SentToProcessorAt { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }

	[JsonProperty("category")]
	public string? Category { get; set; }
}
