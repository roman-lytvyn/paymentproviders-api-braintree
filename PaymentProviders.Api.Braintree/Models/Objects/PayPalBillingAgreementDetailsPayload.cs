using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalBillingAgreementDetailsPayload</c> type.</summary>
public class PayPalBillingAgreementDetailsPayload
{
	[JsonProperty("billingAgreementToken")]
	public string? BillingAgreementToken { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("experienceStatus")]
	public string? ExperienceStatus { get; set; }

	[JsonProperty("customFields")]
	public List<PayPalCustomField>? CustomFields { get; set; }
}
