using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalExperienceProfileInput</c> input.</summary>
public class PayPalExperienceProfileInput
{
	[JsonProperty("brandName")]
	public string? BrandName { get; set; }

	[JsonProperty("landingPageType")]
	public string? LandingPageType { get; set; }

	[JsonProperty("locale")]
	public string? Locale { get; set; }

	[JsonProperty("userAction")]
	public string? UserAction { get; set; }

	[JsonProperty("contactPreference")]
	public string? ContactPreference { get; set; }

	[JsonProperty("shippingPreference")]
	public string? ShippingPreference { get; set; }
}
