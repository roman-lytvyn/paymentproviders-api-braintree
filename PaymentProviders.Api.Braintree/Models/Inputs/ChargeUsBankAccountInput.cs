using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ChargeUsBankAccountInput</c> input.</summary>
public class ChargeUsBankAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("apiRequestKey")]
	public string? ApiRequestKey { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("achType")]
	public string? AchType { get; set; }

	[JsonProperty("options")]
	public ChargeUsBankAccountOptionsInput? Options { get; set; }

	[JsonProperty("transaction")]
	public TransactionInput? Transaction { get; set; }
}
