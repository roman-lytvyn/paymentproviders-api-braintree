using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>InStoreLocation</c> type.</summary>
public class InStoreLocation
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("internalName")]
	public string? InternalName { get; set; }

	[JsonProperty("address")]
	public InStoreLocationAddress? Address { get; set; }

	[JsonProperty("geoCoordinates")]
	public GeoCoordinates? GeoCoordinates { get; set; }

	[JsonProperty("payerId")]
	public string? PayerId { get; set; }

	[JsonProperty("qrCodePaymentsEnabled")]
	public bool? QrCodePaymentsEnabled { get; set; }
}
