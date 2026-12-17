using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestTextDisplayFromInStoreReaderInput</c> input.</summary>
public class RequestTextDisplayFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("title")]
	public string? Title { get; set; }

	[JsonProperty("alignment")]
	public string? Alignment { get; set; }

	[JsonProperty("text")]
	public string? Text { get; set; }

	[JsonProperty("waitForNextRequest")]
	public bool? WaitForNextRequest { get; set; }

	[JsonProperty("displayTimeout")]
	public long? DisplayTimeout { get; set; }
}
