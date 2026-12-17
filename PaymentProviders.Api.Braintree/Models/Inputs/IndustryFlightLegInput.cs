using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>IndustryFlightLegInput</c> input.</summary>
public class IndustryFlightLegInput
{
	[JsonProperty("conjunctionTicket")]
	public string? ConjunctionTicket { get; set; }

	[JsonProperty("exchangeTicket")]
	public string? ExchangeTicket { get; set; }

	[JsonProperty("couponNumber")]
	public string? CouponNumber { get; set; }

	[JsonProperty("serviceClass")]
	public string? ServiceClass { get; set; }

	[JsonProperty("carrierCode")]
	public string? CarrierCode { get; set; }

	[JsonProperty("fareBasisCode")]
	public string? FareBasisCode { get; set; }

	[JsonProperty("flightNumber")]
	public string? FlightNumber { get; set; }

	[JsonProperty("departureDate")]
	public string? DepartureDate { get; set; }

	[JsonProperty("departureAirportCode")]
	public string? DepartureAirportCode { get; set; }

	[JsonProperty("departureTime")]
	public string? DepartureTime { get; set; }

	[JsonProperty("arrivalAirportCode")]
	public string? ArrivalAirportCode { get; set; }

	[JsonProperty("arrivalTime")]
	public string? ArrivalTime { get; set; }

	[JsonProperty("stopoverPermitted")]
	public bool? StopoverPermitted { get; set; }

	[JsonProperty("fareAmount")]
	public string? FareAmount { get; set; }

	[JsonProperty("feeAmount")]
	public string? FeeAmount { get; set; }

	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("endorsementOrRestrictions")]
	public string? EndorsementOrRestrictions { get; set; }
}
