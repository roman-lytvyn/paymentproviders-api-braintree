using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TransactionExternalVaultOptionsInput</c> input.</summary>
public class TransactionExternalVaultOptionsInput
{
	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("verifyingNetworkTransactionId")]
	public string? VerifyingNetworkTransactionId { get; set; }

	[JsonProperty("previousMastercardTransactionLinkId")]
	public string? PreviousMastercardTransactionLinkId { get; set; }
}
