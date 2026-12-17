using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RecurringBillingSubscriptionDescriptorInput</c> input.</summary>
public class RecurringBillingSubscriptionDescriptorInput
{
	[JsonProperty("companyName")]
	public string? CompanyName { get; set; }

	[JsonProperty("phoneNumber")]
	public string? PhoneNumber { get; set; }

	[JsonProperty("url")]
	public string? Url { get; set; }
}
