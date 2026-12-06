using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ChargeRecurringBillingSubscriptionInput</c> input.</summary>
public class ChargeRecurringBillingSubscriptionInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("subscriptionId")]
	public string? SubscriptionId { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("submitForSettlement")]
	public bool? SubmitForSettlement { get; set; }
}
