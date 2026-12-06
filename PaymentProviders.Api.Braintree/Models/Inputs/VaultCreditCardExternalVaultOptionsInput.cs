using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultCreditCardExternalVaultOptionsInput</c> input.</summary>
public class VaultCreditCardExternalVaultOptionsInput
{
	[JsonProperty("verifyingNetworkTransactionId")]
	public string? VerifyingNetworkTransactionId { get; set; }

	[JsonProperty("mastercardTransactionLinkId")]
	public string? MastercardTransactionLinkId { get; set; }
}
