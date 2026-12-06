using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VaultPayPalBillingAgreementPayload</c> type.</summary>
public class VaultPayPalBillingAgreementPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }
}
