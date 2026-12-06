using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RequestFirmwareUpdateFromInStoreReaderInput</c> input.</summary>
public class RequestFirmwareUpdateFromInStoreReaderInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }
}
