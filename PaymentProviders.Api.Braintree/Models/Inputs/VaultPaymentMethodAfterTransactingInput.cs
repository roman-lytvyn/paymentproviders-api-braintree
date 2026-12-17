using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultPaymentMethodAfterTransactingInput</c> input.</summary>
public class VaultPaymentMethodAfterTransactingInput
{
	[JsonProperty("when")]
	public string? When { get; set; }
}
