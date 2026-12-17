using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestCancelFromInStoreReaderInput</c> input.</summary>
public class RequestCancelFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("inStoreContextId")]
	public string? InStoreContextId { get; set; }
}
