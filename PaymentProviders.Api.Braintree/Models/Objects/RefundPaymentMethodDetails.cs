using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>RefundPaymentMethodDetails</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class RefundPaymentMethodDetails
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("refundId")]
	public string? RefundId { get; set; }

	[JsonProperty("refundedFee")]
	public MonetaryAmount? RefundedFee { get; set; }

	[JsonProperty("description")]
	public string? Description { get; set; }

	[JsonProperty("reason")]
	public string? Reason { get; set; }

	[JsonProperty("paymentId")]
	public string? PaymentId { get; set; }
}
