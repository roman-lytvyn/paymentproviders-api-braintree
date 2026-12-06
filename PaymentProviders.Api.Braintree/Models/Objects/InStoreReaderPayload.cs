using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderPayload</c> type.</summary>
public class InStoreReaderPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("reader")]
	public InStoreReader? Reader { get; set; }
}
