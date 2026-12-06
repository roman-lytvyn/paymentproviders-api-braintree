using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeEmvCardPayload</c> type.</summary>
public class TokenizeEmvCardPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }
}
