using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultCreditCardInput</c> input.</summary>
public class VaultCreditCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("verification")]
	public VaultCreditCardVerificationOptionsInput? Verification { get; set; }

	[JsonProperty("externalVault")]
	public VaultCreditCardExternalVaultOptionsInput? ExternalVault { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("accountType")]
	public string? AccountType { get; set; }

	[JsonProperty("billingAddress")]
	public AddressInput? BillingAddress { get; set; }

	[JsonProperty("threeDSecurePassThrough")]
	public ThreeDSecurePassThroughInput? ThreeDSecurePassThrough { get; set; }

	[JsonProperty("threeDSecureAuthenticationId")]
	public string? ThreeDSecureAuthenticationId { get; set; }

	[JsonProperty("riskData")]
	public RiskDataInput? RiskData { get; set; }

	[JsonProperty("makeDefault")]
	public bool? MakeDefault { get; set; }

	[JsonProperty("failOnDuplicatePaymentMethod")]
	public bool? FailOnDuplicatePaymentMethod { get; set; }

	[JsonProperty("failOnDuplicatePaymentMethodForCustomer")]
	public bool? FailOnDuplicatePaymentMethodForCustomer { get; set; }
}
