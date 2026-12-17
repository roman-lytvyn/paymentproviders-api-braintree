using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>IndustryLodgingInput</c> input.</summary>
public class IndustryLodgingInput
{
	[JsonProperty("folioNumber")]
	public string? FolioNumber { get; set; }

	[JsonProperty("checkInDate")]
	public string? CheckInDate { get; set; }

	[JsonProperty("checkOutDate")]
	public string? CheckOutDate { get; set; }

	[JsonProperty("roomRate")]
	public string? RoomRate { get; set; }

	[JsonProperty("roomTax")]
	public string? RoomTax { get; set; }

	[JsonProperty("noShow")]
	public bool? NoShow { get; set; }

	[JsonProperty("advancedDeposit")]
	public bool? AdvancedDeposit { get; set; }

	[JsonProperty("fireSafe")]
	public bool? FireSafe { get; set; }

	[JsonProperty("propertyPhone")]
	public string? PropertyPhone { get; set; }

	[JsonProperty("additionalCharges")]
	public List<IndustryAdditionalChargeInput>? AdditionalCharges { get; set; }
}
