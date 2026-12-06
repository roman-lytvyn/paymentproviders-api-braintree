using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultInStorePaymentMethodAfterTransactingInput</c> input.</summary>
public class VaultInStorePaymentMethodAfterTransactingInput
{
	[JsonProperty("when")]
	public string? When { get; set; }

	[JsonProperty("qrcOverride")]
	public string? QrcOverride { get; set; }
}
