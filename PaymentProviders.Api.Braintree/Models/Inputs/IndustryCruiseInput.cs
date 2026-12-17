using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>IndustryCruiseInput</c> input.</summary>
public class IndustryCruiseInput
{
	[JsonProperty("travelPackage")]
	public string? TravelPackage { get; set; }

	[JsonProperty("lodgingCheckInDate")]
	public string? LodgingCheckInDate { get; set; }

	[JsonProperty("lodgingCheckOutDate")]
	public string? LodgingCheckOutDate { get; set; }

	[JsonProperty("departureDate")]
	public string? DepartureDate { get; set; }

	[JsonProperty("lodgingName")]
	public string? LodgingName { get; set; }
}
