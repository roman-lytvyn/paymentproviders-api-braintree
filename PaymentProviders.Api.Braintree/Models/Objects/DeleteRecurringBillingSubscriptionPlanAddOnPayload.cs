using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeleteRecurringBillingSubscriptionPlanAddOnPayload</c> type.</summary>
public class DeleteRecurringBillingSubscriptionPlanAddOnPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
