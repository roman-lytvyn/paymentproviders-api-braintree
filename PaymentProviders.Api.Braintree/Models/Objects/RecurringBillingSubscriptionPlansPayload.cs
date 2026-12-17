using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlansPayload</c> type.</summary>
public class RecurringBillingSubscriptionPlansPayload
{
	[JsonProperty("plans")]
	public List<RecurringBillingSubscriptionPlan>? Plans { get; set; }
}
