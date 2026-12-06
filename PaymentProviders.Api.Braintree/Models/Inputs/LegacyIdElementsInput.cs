using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LegacyIdElementsInput</c> input.</summary>
public class LegacyIdElementsInput
{
	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }
}
