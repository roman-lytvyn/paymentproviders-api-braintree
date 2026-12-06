using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisableOAuthClientSecretInput</c> input.</summary>
public class DisableOAuthClientSecretInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("secret")]
	public string? Secret { get; set; }
}
