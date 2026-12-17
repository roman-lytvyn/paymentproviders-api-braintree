using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundCreditCardInput</c> input.</summary>
public class RefundCreditCardInput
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
	public CreditCardDetachedRefundOptionsInput? Options { get; set; }
}
