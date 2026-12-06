using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingCycleInput</c> input.</summary>
public class PayPalRecurringBillingCycleInput
{
	[JsonProperty("trial")]
	public bool? Trial { get; set; }

	[JsonProperty("pricingScheme")]
	public PayPalRecurringBillingPricingSchemeInput? PricingScheme { get; set; }

	[JsonProperty("frequencyInterval")]
	public PayPalRecurringBillingFrequencyIntervalInput? FrequencyInterval { get; set; }

	[JsonProperty("billingCycleSequence")]
	public long? BillingCycleSequence { get; set; }

	[JsonProperty("startDate")]
	public string? StartDate { get; set; }

	[JsonProperty("numberOfExecutions")]
	public long? NumberOfExecutions { get; set; }
}
