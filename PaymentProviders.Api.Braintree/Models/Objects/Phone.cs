using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Phone</c> type.</summary>
public class Phone
{
	[JsonProperty("countryPhoneCode")]
	public string? CountryPhoneCode { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("extensionNumber")]
	public string? ExtensionNumber { get; set; }
}
