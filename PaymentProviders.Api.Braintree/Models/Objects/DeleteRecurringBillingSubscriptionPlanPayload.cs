using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteRecurringBillingSubscriptionPlanPayload</c> type.</summary>
public class DeleteRecurringBillingSubscriptionPlanPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
