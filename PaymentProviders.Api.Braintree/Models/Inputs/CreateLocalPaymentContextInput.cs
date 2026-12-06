using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateLocalPaymentContextInput</c> input.</summary>
public class CreateLocalPaymentContextInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentContext")]
	public LocalPaymentContextInput? PaymentContext { get; set; }
}
