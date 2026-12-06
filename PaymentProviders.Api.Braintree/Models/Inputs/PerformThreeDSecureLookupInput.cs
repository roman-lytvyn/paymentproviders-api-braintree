using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PerformThreeDSecureLookupInput</c> input.</summary>
public class PerformThreeDSecureLookupInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("dfReferenceId")]
	public string? DfReferenceId { get; set; }

	[JsonProperty("deviceId")]
	public string? DeviceId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("amount")]
	public string? Amount { get; set; }

	[JsonProperty("transactionInformation")]
	public ThreeDSecureLookupTransactionInformationInput? TransactionInformation { get; set; }

	[JsonProperty("cardholderInformation")]
	public ThreeDSecureLookupCardholderInformationInput? CardholderInformation { get; set; }

	[JsonProperty("requestAuthenticationChallenge")]
	public bool? RequestAuthenticationChallenge { get; set; }

	[JsonProperty("requestedExemptionType")]
	public string? RequestedExemptionType { get; set; }

	[JsonProperty("clientInformation")]
	public ThreeDSecureLookupClientInformationInput? ClientInformation { get; set; }

	[JsonProperty("dataOnlyRequested")]
	public bool? DataOnlyRequested { get; set; }

	[JsonProperty("cardAdd")]
	public bool? CardAdd { get; set; }

	[JsonProperty("merchantInitiatedRequest")]
	public ThreeDSecureMerchantInitiatedRequestInput? MerchantInitiatedRequest { get; set; }
}
