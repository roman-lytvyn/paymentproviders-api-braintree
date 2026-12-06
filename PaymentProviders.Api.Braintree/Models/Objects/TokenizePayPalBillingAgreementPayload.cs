using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>TokenizePayPalBillingAgreementPayload</c> type.</summary>
public class TokenizePayPalBillingAgreementPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }
}
