using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalBillingAgreementExperienceProfileInput</c> input.</summary>
public class PayPalBillingAgreementExperienceProfileInput
{
	[JsonProperty("brandName")]
	public string? BrandName { get; set; }

	[JsonProperty("landingPageType")]
	public string? LandingPageType { get; set; }

	[JsonProperty("locale")]
	public string? Locale { get; set; }

	[JsonProperty("userAction")]
	public string? UserAction { get; set; }

	[JsonProperty("shippingPreference")]
	public string? ShippingPreference { get; set; }
}
