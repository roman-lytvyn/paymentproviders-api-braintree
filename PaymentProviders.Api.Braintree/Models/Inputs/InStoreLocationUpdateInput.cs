using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocationUpdateInput</c> input.</summary>
public class InStoreLocationUpdateInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("internalName")]
	public string? InternalName { get; set; }

	[JsonProperty("address")]
	public InStoreLocationAddressUpdateInput? Address { get; set; }

	[JsonProperty("payerId")]
	public string? PayerId { get; set; }

	[JsonProperty("enableQRCodePayments")]
	public bool? EnableQRCodePayments { get; set; }
}
