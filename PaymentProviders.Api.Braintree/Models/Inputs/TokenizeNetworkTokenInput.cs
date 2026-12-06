using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeNetworkTokenInput</c> input.</summary>
public class TokenizeNetworkTokenInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("networkToken")]
	public NetworkTokenInput? NetworkToken { get; set; }
}
