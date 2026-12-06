using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlanAddOnsPayload</c> type.</summary>
public class RecurringBillingSubscriptionPlanAddOnsPayload
{
	[JsonProperty("addOns")]
	public List<RecurringBillingSubscriptionPlanAddOn>? AddOns { get; set; }
}
