using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionConnectionEdge</c> type.</summary>
public class RecurringBillingSubscriptionConnectionEdge
{
	[JsonProperty("cursor")]
	public string? Cursor { get; set; }

	[JsonProperty("node")]
	public RecurringBillingSubscription? Node { get; set; }
}
