using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultPaymentMethodInput</c> input.</summary>
public class VaultPaymentMethodInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("verification")]
	public PaymentMethodVerificationOptionsInput? Verification { get; set; }

	[JsonProperty("customerId")]
	public string? CustomerId { get; set; }

	[JsonProperty("threeDSecurePassThrough")]
	public ThreeDSecurePassThroughInput? ThreeDSecurePassThrough { get; set; }

	[JsonProperty("threeDSecureAuthenticationId")]
	public string? ThreeDSecureAuthenticationId { get; set; }

	[JsonProperty("riskData")]
	public RiskDataInput? RiskData { get; set; }

	[JsonProperty("makeDefault")]
	public bool? MakeDefault { get; set; }
}
