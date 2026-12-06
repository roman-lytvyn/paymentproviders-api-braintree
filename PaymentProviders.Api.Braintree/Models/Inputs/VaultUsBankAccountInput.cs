using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultUsBankAccountInput</c> input.</summary>
public class VaultUsBankAccountInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("verificationMerchantAccountId")]
	public string? VerificationMerchantAccountId { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("verificationMethod")]
	public string? VerificationMethod { get; set; }

	[JsonProperty("verificationAddOns")]
	public List<string>? VerificationAddOns { get; set; }

	[JsonProperty("makeDefault")]
	public bool? MakeDefault { get; set; }

	[JsonProperty("achMandate")]
	public string? AchMandate { get; set; }

	[JsonProperty("achMandateAcceptedAt")]
	public string? AchMandateAcceptedAt { get; set; }
}
