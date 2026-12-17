using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlanDiscountsPayload</c> type.</summary>
public class RecurringBillingSubscriptionPlanDiscountsPayload
{
	[JsonProperty("discounts")]
	public List<RecurringBillingSubscriptionPlanDiscount>? Discounts { get; set; }
}
