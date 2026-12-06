using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionRetainExistingAddOnsInput</c> input.</summary>
public class RecurringBillingSubscriptionRetainExistingAddOnsInput
{
	[JsonProperty("add")]
	public List<RecurringBillingSubscriptionAddOnInput>? Add { get; set; }

	[JsonProperty("edit")]
	public List<RecurringBillingSubscriptionAddOnInput>? Edit { get; set; }

	[JsonProperty("remove")]
	public List<string>? Remove { get; set; }
}
