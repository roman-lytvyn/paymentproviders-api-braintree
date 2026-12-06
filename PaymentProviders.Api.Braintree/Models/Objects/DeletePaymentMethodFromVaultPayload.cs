using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DeletePaymentMethodFromVaultPayload</c> type.</summary>
public class DeletePaymentMethodFromVaultPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }
}
