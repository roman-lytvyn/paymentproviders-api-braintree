using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerifyPaymentMethodPayload</c> type.</summary>
public class VerifyPaymentMethodPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("verification")]
	public Verification? Verification { get; set; }
}
