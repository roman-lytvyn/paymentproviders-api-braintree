using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateUniversalAccessTokenPayload</c> type.</summary>
public class CreateUniversalAccessTokenPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("accessToken")]
	public AccessToken? AccessToken { get; set; }
}
