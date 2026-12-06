using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AccessToken</c> type.</summary>
public class AccessToken
{
	[JsonProperty("accessToken")]
	public string? AccessTokenValue { get; set; }

	[JsonProperty("refreshToken")]
	public string? RefreshToken { get; set; }

	[JsonProperty("tokenType")]
	public string? TokenType { get; set; }

	[JsonProperty("expiresAt")]
	public string? ExpiresAt { get; set; }
}
