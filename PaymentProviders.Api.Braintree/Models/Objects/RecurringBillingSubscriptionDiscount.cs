using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionDiscount</c> type.</summary>
public class RecurringBillingSubscriptionDiscount
{
	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("quantity")]
	public long? Quantity { get; set; }

	[JsonProperty("currentBillingCycle")]
	public long? CurrentBillingCycle { get; set; }

	[JsonProperty("numberOfBillingCycles")]
	public long? NumberOfBillingCycles { get; set; }

	[JsonProperty("discountId")]
	public string? DiscountId { get; set; }
}
