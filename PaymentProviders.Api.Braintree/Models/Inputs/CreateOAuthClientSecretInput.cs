using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateOAuthClientSecretInput</c> input.</summary>
public class CreateOAuthClientSecretInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
