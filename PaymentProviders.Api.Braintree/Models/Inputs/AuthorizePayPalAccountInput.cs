using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>AuthorizePayPalAccountInput</c> input.</summary>
public class AuthorizePayPalAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("options")]
	public AuthorizePayPalAccountOptionsInput? Options { get; set; }

	[JsonProperty("transaction")]
	public TransactionInput? Transaction { get; set; }
}
