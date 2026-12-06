using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionAddOnInput</c> input.</summary>
public class RecurringBillingSubscriptionAddOnInput
{
	[JsonProperty("addOnId")]
	public string? AddOnId { get; set; }

	[JsonProperty("quantity")]
	public long? Quantity { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }
}
