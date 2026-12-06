using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateOAuthClientSecretPayload</c> type.</summary>
public class CreateOAuthClientSecretPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("secret")]
	public string? Secret { get; set; }
}
