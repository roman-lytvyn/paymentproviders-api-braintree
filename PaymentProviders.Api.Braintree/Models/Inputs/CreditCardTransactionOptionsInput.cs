using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreditCardTransactionOptionsInput</c> input.</summary>
public class CreditCardTransactionOptionsInput
{
	[JsonProperty("externalVault")]
	public TransactionExternalVaultOptionsInput? ExternalVault { get; set; }

	[JsonProperty("billingAddress")]
	public AddressInput? BillingAddress { get; set; }

	[JsonProperty("accountType")]
	public string? AccountType { get; set; }

	[JsonProperty("tokenizedCvv")]
	public string? TokenizedCvv { get; set; }

	[JsonProperty("fraudTools")]
	public CreditCardFraudToolsOptionsInput? FraudTools { get; set; }

	[JsonProperty("threeDSecureAuthentication")]
	public ThreeDSecureAuthenticationInput? ThreeDSecureAuthentication { get; set; }

	[JsonProperty("scaExemption")]
	public string? ScaExemption { get; set; }

	[JsonProperty("installmentCount")]
	public long? InstallmentCount { get; set; }
}
