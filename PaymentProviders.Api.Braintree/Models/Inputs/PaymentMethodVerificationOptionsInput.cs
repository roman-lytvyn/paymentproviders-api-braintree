using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethodVerificationOptionsInput</c> input.</summary>
public class PaymentMethodVerificationOptionsInput
{
	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("skip")]
	public bool? Skip { get; set; }
}
