using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PhoneInput</c> input.</summary>
public class PhoneInput
{
	[JsonProperty("countryPhoneCode")]
	public string? CountryPhoneCode { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("extensionNumber")]
	public string? ExtensionNumber { get; set; }
}
