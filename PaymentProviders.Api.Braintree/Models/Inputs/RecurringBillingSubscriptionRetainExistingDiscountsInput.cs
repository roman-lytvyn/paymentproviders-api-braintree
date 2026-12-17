using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionRetainExistingDiscountsInput</c> input.</summary>
public class RecurringBillingSubscriptionRetainExistingDiscountsInput
{
	[JsonProperty("add")]
	public List<RecurringBillingSubscriptionDiscountInput>? Add { get; set; }

	[JsonProperty("edit")]
	public List<RecurringBillingSubscriptionDiscountInput>? Edit { get; set; }

	[JsonProperty("remove")]
	public List<string>? Remove { get; set; }
}
