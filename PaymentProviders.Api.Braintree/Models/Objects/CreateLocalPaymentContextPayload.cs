using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateLocalPaymentContextPayload</c> type.</summary>
public class CreateLocalPaymentContextPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentContext")]
	public LocalPaymentContext? PaymentContext { get; set; }
}
