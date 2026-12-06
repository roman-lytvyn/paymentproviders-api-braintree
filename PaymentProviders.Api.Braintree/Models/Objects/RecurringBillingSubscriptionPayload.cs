using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionPayload</c> type.</summary>
public class RecurringBillingSubscriptionPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("subscription")]
	public RecurringBillingSubscription? Subscription { get; set; }
}
