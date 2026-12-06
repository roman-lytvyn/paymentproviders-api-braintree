using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ThreeDSecureMerchantInitiatedRequestInput</c> input.</summary>
public class ThreeDSecureMerchantInitiatedRequestInput
{
	[JsonProperty("requestType")]
	public string? RequestType { get; set; }

	[JsonProperty("priorAuthentication")]
	public ThreeDSecurePriorAuthenticationInput? PriorAuthentication { get; set; }

	[JsonProperty("merchantOnRecordName")]
	public string? MerchantOnRecordName { get; set; }
}
