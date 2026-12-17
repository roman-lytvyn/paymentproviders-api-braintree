using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalBillingAgreementDetailsInput</c> input.</summary>
public class PayPalBillingAgreementDetailsInput
{
	[JsonProperty("billingAgreementToken")]
	public string? BillingAgreementToken { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }
}
