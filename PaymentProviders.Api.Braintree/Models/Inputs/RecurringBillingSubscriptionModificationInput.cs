using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionModificationInput</c> input.</summary>
public class RecurringBillingSubscriptionModificationInput
{
	[JsonProperty("retainExisting")]
	public RecurringBillingSubscriptionRetainExistingModificationsInput? RetainExisting { get; set; }

	[JsonProperty("replaceExisting")]
	public RecurringBillingSubscriptionReplaceExistingModificationsInput? ReplaceExisting { get; set; }
}
