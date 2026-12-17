using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingPricingSchemeInput</c> input.</summary>
public class PayPalRecurringBillingPricingSchemeInput
{
	[JsonProperty("pricingModel")]
	public string? PricingModel { get; set; }

	[JsonProperty("price")]
	public string? Price { get; set; }

	[JsonProperty("reloadThresholdAmount")]
	public string? ReloadThresholdAmount { get; set; }
}
