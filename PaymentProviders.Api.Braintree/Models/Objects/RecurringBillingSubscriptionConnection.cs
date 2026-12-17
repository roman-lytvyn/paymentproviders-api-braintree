using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionConnection</c> type.</summary>
public class RecurringBillingSubscriptionConnection
{
	[JsonProperty("edges")]
	public List<RecurringBillingSubscriptionConnectionEdge>? Edges { get; set; }

	[JsonProperty("pageInfo")]
	public PageInfo? PageInfo { get; set; }
}
