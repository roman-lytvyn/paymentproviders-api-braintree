using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReader</c> type.</summary>
public class InStoreReader
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("vendor")]
	public InStoreReaderVendor? Vendor { get; set; }

	[JsonProperty("location")]
	public InStoreLocation? Location { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("pairedAt")]
	public string? PairedAt { get; set; }

	[JsonProperty("lastSeenAt")]
	public string? LastSeenAt { get; set; }

	[JsonProperty("offlineSince")]
	public string? OfflineSince { get; set; }

	[JsonProperty("softwareVersion")]
	public string? SoftwareVersion { get; set; }
}
