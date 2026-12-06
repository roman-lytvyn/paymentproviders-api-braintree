using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>BinRecord</c> type.</summary>
public class BinRecord
{
	[JsonProperty("prepaid")]
	public string? Prepaid { get; set; }

	[JsonProperty("healthcare")]
	public string? Healthcare { get; set; }

	[JsonProperty("debit")]
	public string? Debit { get; set; }

	[JsonProperty("durbinRegulated")]
	public string? DurbinRegulated { get; set; }

	[JsonProperty("commercial")]
	public string? Commercial { get; set; }

	[JsonProperty("payroll")]
	public string? Payroll { get; set; }

	[JsonProperty("issuingBank")]
	public string? IssuingBank { get; set; }

	[JsonProperty("countryOfIssuance")]
	public string? CountryOfIssuance { get; set; }

	[JsonProperty("productId")]
	public string? ProductId { get; set; }

	[JsonProperty("prepaidReloadable")]
	public string? PrepaidReloadable { get; set; }

	[JsonProperty("business")]
	public string? Business { get; set; }

	[JsonProperty("consumer")]
	public string? Consumer { get; set; }

	[JsonProperty("corporate")]
	public string? Corporate { get; set; }

	[JsonProperty("purchase")]
	public string? Purchase { get; set; }
}
