using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreReaderVendor</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class InStoreReaderVendor
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("model")]
	public string? Model { get; set; }

	[JsonProperty("osVersion")]
	public string? OsVersion { get; set; }

	[JsonProperty("serialNumber")]
	public string? SerialNumber { get; set; }
}
