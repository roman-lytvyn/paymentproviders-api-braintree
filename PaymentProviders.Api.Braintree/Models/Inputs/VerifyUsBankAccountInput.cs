using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VerifyUsBankAccountInput</c> input.</summary>
public class VerifyUsBankAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("verificationMethod")]
	public string? VerificationMethod { get; set; }

	[JsonProperty("verificationAddOns")]
	public List<string>? VerificationAddOns { get; set; }
}
