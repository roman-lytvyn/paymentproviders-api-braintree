using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ChargePayPalAccountInput</c> input.</summary>
public class ChargePayPalAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("options")]
	public ChargePayPalAccountOptionsInput? Options { get; set; }

	[JsonProperty("transaction")]
	public TransactionInput? Transaction { get; set; }
}
