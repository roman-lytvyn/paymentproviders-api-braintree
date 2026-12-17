using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>GenerateEditFundingInstrumentUrlInput</c> input.</summary>
public class GenerateEditFundingInstrumentUrlInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("vaultedBillingAgreementId")]
	public string? VaultedBillingAgreementId { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("cancelUrl")]
	public string? CancelUrl { get; set; }

	[JsonProperty("paypalRiskCorrelationId")]
	public string? PaypalRiskCorrelationId { get; set; }
}
