using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteOAuthClientSecretInput</c> input.</summary>
public class DeleteOAuthClientSecretInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("secret")]
	public string? Secret { get; set; }
}
