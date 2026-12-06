using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionAddOn</c> type.</summary>
public class RecurringBillingSubscriptionAddOn
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("quantity")]
	public long? Quantity { get; set; }

	[JsonProperty("currentBillingCycle")]
	public long? CurrentBillingCycle { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("addOnId")]
	public string? AddOnId { get; set; }
}
