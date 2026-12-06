using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateNonInstantLocalPaymentContextInput</c> input.</summary>
public class CreateNonInstantLocalPaymentContextInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentContext")]
	public NonInstantLocalPaymentContextInput? PaymentContext { get; set; }
}
