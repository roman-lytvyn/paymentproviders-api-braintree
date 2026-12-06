using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PerformThreeDSecureLookupPayload</c> type.</summary>
public class PerformThreeDSecureLookupPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("threeDSecureLookupData")]
	public ThreeDSecureLookupData? ThreeDSecureLookupData { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }
}
