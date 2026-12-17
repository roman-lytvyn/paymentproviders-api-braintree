using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateClientTokenPayload</c> type.</summary>
public class CreateClientTokenPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("clientToken")]
	public string? ClientToken { get; set; }
}
