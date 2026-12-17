using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CancelRecurringBillingSubscriptionInput</c> input.</summary>
public class CancelRecurringBillingSubscriptionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("subscriptionId")]
	public string? SubscriptionId { get; set; }
}
