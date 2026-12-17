using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>processorResponse</c> of <c>PaymentStatusEvent</c>: the fields of <c>TransactionAuthorizationProcessorResponse</c>, <c>TransactionSettlementProcessorResponse</c>, <c>TransactionAuthorizationAdjustmentProcessorResponse</c>.</summary>
public class PaymentStatusEventProcessorResponse
{
	[JsonProperty("legacyCode")]
	public string? LegacyCode { get; set; }

	[JsonProperty("message")]
	public string? Message { get; set; }

	[JsonProperty("cvvResponse")]
	public string? CvvResponse { get; set; }

	[JsonProperty("avsPostalCodeResponse")]
	public string? AvsPostalCodeResponse { get; set; }

	[JsonProperty("avsStreetAddressResponse")]
	public string? AvsStreetAddressResponse { get; set; }

	[JsonProperty("authorizationId")]
	public string? AuthorizationId { get; set; }

	[JsonProperty("additionalInformation")]
	public string? AdditionalInformation { get; set; }

	[JsonProperty("retrievalReferenceNumber")]
	public string? RetrievalReferenceNumber { get; set; }

	[JsonProperty("emvData")]
	public string? EmvData { get; set; }

	[JsonProperty("mastercardTransactionLinkId")]
	public string? MastercardTransactionLinkId { get; set; }

	[JsonProperty("achReturnCode")]
	public string? AchReturnCode { get; set; }

	[JsonProperty("achRejectReason")]
	public string? AchRejectReason { get; set; }

	[JsonProperty("declineType")]
	public string? DeclineType { get; set; }
}
