using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionReplaceExistingModificationsInput</c> input.</summary>
public class RecurringBillingSubscriptionReplaceExistingModificationsInput
{
	[JsonProperty("addOns")]
	public List<RecurringBillingSubscriptionAddOnInput>? AddOns { get; set; }

	[JsonProperty("discounts")]
	public List<RecurringBillingSubscriptionDiscountInput>? Discounts { get; set; }
}
