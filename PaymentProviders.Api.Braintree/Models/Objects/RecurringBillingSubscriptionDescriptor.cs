using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionDescriptor</c> type.</summary>
public class RecurringBillingSubscriptionDescriptor
{
	[JsonProperty("companyName")]
	public string? CompanyName { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }
}
