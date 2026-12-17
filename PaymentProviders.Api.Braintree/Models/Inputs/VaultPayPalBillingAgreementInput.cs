using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultPayPalBillingAgreementInput</c> input.</summary>
public class VaultPayPalBillingAgreementInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("billingAgreementId")]
	public string? BillingAgreementId { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("indirectPayee")]
	public PayPalAccountInput? IndirectPayee { get; set; }
}
