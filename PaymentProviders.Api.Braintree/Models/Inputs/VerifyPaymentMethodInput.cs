using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerifyPaymentMethodInput</c> input.</summary>
public class VerifyPaymentMethodInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }
}
