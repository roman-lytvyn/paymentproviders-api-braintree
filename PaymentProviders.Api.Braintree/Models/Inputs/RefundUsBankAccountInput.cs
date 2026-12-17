using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundUsBankAccountInput</c> input.</summary>
public class RefundUsBankAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("options")]
	public ChargeUsBankAccountOptionsInput? Options { get; set; }

	[JsonProperty("refund")]
	public DetachedRefundInput? Refund { get; set; }
}
