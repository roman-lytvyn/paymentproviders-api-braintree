using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeEvidence</c> interface: <see cref="TypeName"/> says which type came back.</summary>
public class DisputeEvidence
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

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

	[JsonProperty("content")]
	public string? Content { get; set; }
}
