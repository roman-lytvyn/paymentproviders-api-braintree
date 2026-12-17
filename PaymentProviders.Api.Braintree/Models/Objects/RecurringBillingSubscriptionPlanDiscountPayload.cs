using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlanDiscountPayload</c> type.</summary>
public class RecurringBillingSubscriptionPlanDiscountPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("discount")]
	public RecurringBillingSubscriptionPlanDiscount? Discount { get; set; }
}
