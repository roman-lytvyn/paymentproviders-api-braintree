using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureAuthentication</c> type.</summary>
public class ThreeDSecureAuthentication
{
	[JsonProperty("cavv")]
	public string? Cavv { get; set; }

	[JsonProperty("directoryServerTransactionId")]
	public string? DirectoryServerTransactionId { get; set; }

	[JsonProperty("eciFlag")]
	public string? EciFlag { get; set; }

	[JsonProperty("liabilityShifted")]
	public bool? LiabilityShifted { get; set; }

	[JsonProperty("liabilityShiftPossible")]
	public bool? LiabilityShiftPossible { get; set; }

	[JsonProperty("cardEnrolled")]
	public string? CardEnrolled { get; set; }

	[JsonProperty("authenticationStatus")]
	public string? AuthenticationStatus { get; set; }

	[JsonProperty("version")]
	public string? Version { get; set; }

	[JsonProperty("xId")]
	public string? XId { get; set; }

	[JsonProperty("threeDSecureServerTransactionId")]
	public string? ThreeDSecureServerTransactionId { get; set; }

	[JsonProperty("acsTransactionId")]
	public string? AcsTransactionId { get; set; }

	[JsonProperty("paresStatus")]
	public string? ParesStatus { get; set; }

	[JsonProperty("transactionStatus")]
	public string? TransactionStatus { get; set; }

	[JsonProperty("transactionStatusReason")]
	public string? TransactionStatusReason { get; set; }
}
