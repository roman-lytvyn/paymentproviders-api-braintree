using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizePayPalBillingAgreementInput</c> input.</summary>
public class TokenizePayPalBillingAgreementInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("billingAgreement")]
	public PayPalBillingAgreementInput? BillingAgreement { get; set; }
}
