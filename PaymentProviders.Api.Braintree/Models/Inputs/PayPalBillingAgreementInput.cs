using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PayPalBillingAgreementInput</c> input.</summary>
public class PayPalBillingAgreementInput
{
	[JsonProperty("billingAgreementToken")]
	public string? BillingAgreementToken { get; set; }
}
