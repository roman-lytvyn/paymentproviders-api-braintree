using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionOptionsInput</c> input.</summary>
public class RecurringBillingSubscriptionOptionsInput
{
	[JsonProperty("startImmediately")]
	public bool? StartImmediately { get; set; }

	[JsonProperty("startDate")]
	public RecurringBillingSubscriptionStartDateInput? StartDate { get; set; }
}
