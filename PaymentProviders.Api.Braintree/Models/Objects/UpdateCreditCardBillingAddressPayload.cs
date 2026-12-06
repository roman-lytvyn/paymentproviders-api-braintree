using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>UpdateCreditCardBillingAddressPayload</c> type.</summary>
public class UpdateCreditCardBillingAddressPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("paymentMethod")]
	public PaymentMethod? PaymentMethod { get; set; }

	[JsonProperty("verification")]
	public Verification? Verification { get; set; }
}
