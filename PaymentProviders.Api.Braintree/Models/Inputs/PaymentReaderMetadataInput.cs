using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentReaderMetadataInput</c> input.</summary>
public class PaymentReaderMetadataInput
{
	[JsonProperty("inputMode")]
	public string? InputMode { get; set; }

	[JsonProperty("deviceId")]
	public string? DeviceId { get; set; }

	[JsonProperty("storeId")]
	public string? StoreId { get; set; }

	[JsonProperty("readerName")]
	public string? ReaderName { get; set; }

	[JsonProperty("deferredAuthorization")]
	public bool? DeferredAuthorization { get; set; }
}
