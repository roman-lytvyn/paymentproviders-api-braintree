using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ChargePayPalAccountOptionsInput</c> input.</summary>
public class ChargePayPalAccountOptionsInput
{
	[JsonProperty("customField")]
	public string? CustomField { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }
}
