using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizeCustomActionsPaymentMethodPayload</c> type.</summary>
public class TokenizeCustomActionsPaymentMethodPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }
}
