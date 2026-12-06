using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateClientTokenInput</c> input.</summary>
public class CreateClientTokenInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("clientToken")]
	public ClientTokenInput? ClientToken { get; set; }
}
