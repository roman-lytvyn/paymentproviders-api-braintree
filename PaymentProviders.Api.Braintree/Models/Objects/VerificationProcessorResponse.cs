using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerificationProcessorResponse</c> type.</summary>
public class VerificationProcessorResponse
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

	[JsonProperty("additionalInformation")]
	public string? AdditionalInformation { get; set; }

	[JsonProperty("mastercardTransactionLinkId")]
	public string? MastercardTransactionLinkId { get; set; }
}
