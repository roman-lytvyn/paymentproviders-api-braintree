using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingPlanMetadataInput</c> input.</summary>
public class PayPalRecurringBillingPlanMetadataInput
{
	[JsonProperty("name")]
	public string? Name { get; set; }

	[JsonProperty("product")]
	public PayPalRecurringBillingProductInput? Product { get; set; }

	[JsonProperty("billingCycles")]
	public List<PayPalRecurringBillingCycleInput>? BillingCycles { get; set; }

	[JsonProperty("oneTimeCharges")]
	public PayPalRecurringBillingOneTimeChargesInput? OneTimeCharges { get; set; }

	[JsonProperty("totalAmount")]
	public string? TotalAmount { get; set; }

	[JsonProperty("taxAmount")]
	public string? TaxAmount { get; set; }

	[JsonProperty("currencyCode")]
	public string? CurrencyCode { get; set; }
}
