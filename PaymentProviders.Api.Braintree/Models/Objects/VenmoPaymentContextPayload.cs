using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPaymentContextPayload</c> type.</summary>
public class VenmoPaymentContextPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("venmoPaymentContext")]
	public VenmoPaymentContext? VenmoPaymentContext { get; set; }
}
