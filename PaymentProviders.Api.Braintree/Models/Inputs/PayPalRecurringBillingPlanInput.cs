using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalRecurringBillingPlanInput</c> input.</summary>
public class PayPalRecurringBillingPlanInput
{
	[JsonProperty("planType")]
	public string? PlanType { get; set; }

	[JsonProperty("planMetadata")]
	public PayPalRecurringBillingPlanMetadataInput? PlanMetadata { get; set; }
}
