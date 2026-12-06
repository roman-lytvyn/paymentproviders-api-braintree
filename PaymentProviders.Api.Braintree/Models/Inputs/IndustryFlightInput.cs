using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>IndustryFlightInput</c> input.</summary>
public class IndustryFlightInput
{
	[JsonProperty("passengerFirstName")]
	public string? PassengerFirstName { get; set; }

	[JsonProperty("passengerLastName")]
	public string? PassengerLastName { get; set; }

	[JsonProperty("passengerMiddleInitial")]
	public string? PassengerMiddleInitial { get; set; }

	[JsonProperty("passengerTitle")]
	public string? PassengerTitle { get; set; }

	[JsonProperty("dateOfBirth")]
	public string? DateOfBirth { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("issuedDate")]
	public string? IssuedDate { get; set; }

	[JsonProperty("travelAgencyName")]
	public string? TravelAgencyName { get; set; }

	[JsonProperty("travelAgencyCode")]
	public string? TravelAgencyCode { get; set; }

	[JsonProperty("ticketNumber")]
	public string? TicketNumber { get; set; }

	[JsonProperty("issuingCarrierCode")]
	public string? IssuingCarrierCode { get; set; }

	[JsonProperty("customerCode")]
	public string? CustomerCode { get; set; }

	[JsonProperty("fareAmount")]
	public string? FareAmount { get; set; }

	[JsonProperty("feeAmount")]
	public string? FeeAmount { get; set; }

	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("restrictedTicket")]
	public bool? RestrictedTicket { get; set; }

	[JsonProperty("arrivalDate")]
	public string? ArrivalDate { get; set; }

	[JsonProperty("ticketIssuerAddress")]
	public AddressInput? TicketIssuerAddress { get; set; }

	[JsonProperty("legs")]
	public List<IndustryFlightLegInput>? Legs { get; set; }
}
