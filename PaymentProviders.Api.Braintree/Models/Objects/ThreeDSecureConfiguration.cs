using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureConfiguration</c> type.</summary>
public class ThreeDSecureConfiguration
{
	[JsonProperty("cardinalAuthenticationJWT")]
	public string? CardinalAuthenticationJWT { get; set; }

	[JsonProperty("cardinalSongbirdUrl")]
	public string? CardinalSongbirdUrl { get; set; }

	[JsonProperty("cardinalSongbirdIdentityHash")]
	public string? CardinalSongbirdIdentityHash { get; set; }
}
