using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPlanPayload</c> type.</summary>
public class RecurringBillingSubscriptionPlanPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("plan")]
	public RecurringBillingSubscriptionPlan? Plan { get; set; }
}
