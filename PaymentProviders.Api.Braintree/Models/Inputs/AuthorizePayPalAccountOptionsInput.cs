using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AuthorizePayPalAccountOptionsInput</c> input.</summary>
public class AuthorizePayPalAccountOptionsInput
{
	[JsonProperty("customField")]
	public string? CustomField { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }
}
