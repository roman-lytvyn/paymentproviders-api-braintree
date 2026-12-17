using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateNonInstantLocalPaymentContextPayload</c> type.</summary>
public class CreateNonInstantLocalPaymentContextPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentContext")]
	public LocalPaymentContext? PaymentContext { get; set; }
}
