using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>OAuthClientSecret</c> type.</summary>
public class OAuthClientSecret
{
	[JsonProperty("maskedSecret")]
	public string? MaskedSecret { get; set; }

	[JsonProperty("disabled")]
	public bool? Disabled { get; set; }
}
