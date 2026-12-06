using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisableOAuthClientSecretPayload</c> type.</summary>
public class DisableOAuthClientSecretPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("oauthClientSecret")]
	public OAuthClientSecret? OauthClientSecret { get; set; }
}
