using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>NetworkTokenInput</c> input.</summary>
public class NetworkTokenInput
{
	[JsonProperty("cryptogram")]
	public string? Cryptogram { get; set; }

	[JsonProperty("eCommerceIndicator")]
	public string? ECommerceIndicator { get; set; }

	[JsonProperty("expirationMonth")]
	public string? ExpirationMonth { get; set; }

	[JsonProperty("expirationYear")]
	public string? ExpirationYear { get; set; }

	[JsonProperty("number")]
	public string? Number { get; set; }

	[JsonProperty("originDetails")]
	public NetworkTokenOriginDetailsInput? OriginDetails { get; set; }
}
