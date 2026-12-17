using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundInStoreCreditCardInput</c> input.</summary>
public class RefundInStoreCreditCardInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("refund")]
	public DetachedRefundInput? Refund { get; set; }

	[JsonProperty("options")]
	public InStoreCreditCardRefundOptionsInput? Options { get; set; }
}
