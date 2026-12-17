using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionStatusEvent</c> type.</summary>
public class RecurringBillingSubscriptionStatusEvent
{
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("balance")]
	public string? Balance { get; set; }

	[JsonProperty("price")]
	public string? Price { get; set; }

	[JsonProperty("subscriptionSource")]
	public string? SubscriptionSource { get; set; }

	[JsonProperty("timestamp")]
	public string? Timestamp { get; set; }

	[JsonProperty("planId")]
	public string? PlanId { get; set; }

	[JsonProperty("currencyIsoCode")]
	public string? CurrencyIsoCode { get; set; }
}
