using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>OAuthApplication</c> type.</summary>
public class OAuthApplication
{
	[JsonProperty("clientId")]
	public string? ClientId { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }
}
