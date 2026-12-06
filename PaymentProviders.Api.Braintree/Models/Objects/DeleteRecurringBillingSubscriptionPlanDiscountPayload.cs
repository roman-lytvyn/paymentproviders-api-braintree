using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteRecurringBillingSubscriptionPlanDiscountPayload</c> type.</summary>
public class DeleteRecurringBillingSubscriptionPlanDiscountPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
