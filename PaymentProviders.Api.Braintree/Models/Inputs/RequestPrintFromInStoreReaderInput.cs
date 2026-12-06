using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestPrintFromInStoreReaderInput</c> input.</summary>
public class RequestPrintFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("contents")]
	public List<InStorePrintContentInput>? Contents { get; set; }
}
