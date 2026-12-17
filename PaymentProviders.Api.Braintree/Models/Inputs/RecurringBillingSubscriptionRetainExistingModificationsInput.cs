using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionRetainExistingModificationsInput</c> input.</summary>
public class RecurringBillingSubscriptionRetainExistingModificationsInput
{
	[JsonProperty("addOns")]
	public RecurringBillingSubscriptionRetainExistingAddOnsInput? AddOns { get; set; }

	[JsonProperty("discounts")]
	public RecurringBillingSubscriptionRetainExistingDiscountsInput? Discounts { get; set; }
}
