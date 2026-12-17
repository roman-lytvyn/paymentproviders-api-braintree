using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestAuthorizeFromInStoreReaderInput</c> input.</summary>
public class RequestAuthorizeFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("transaction")]
	public InStoreAuthorizationInput? Transaction { get; set; }
}
