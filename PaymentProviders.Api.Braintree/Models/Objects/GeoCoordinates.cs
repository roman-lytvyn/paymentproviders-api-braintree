using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>GeoCoordinates</c> type.</summary>
public class GeoCoordinates
{
	[JsonProperty("latitude")]
	public decimal? Latitude { get; set; }

	[JsonProperty("longitude")]
	public decimal? Longitude { get; set; }
}
