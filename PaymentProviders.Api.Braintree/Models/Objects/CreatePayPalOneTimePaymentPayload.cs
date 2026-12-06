using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreatePayPalOneTimePaymentPayload</c> type.</summary>
public class CreatePayPalOneTimePaymentPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("approvalUrl")]
	public string? ApprovalUrl { get; set; }

	[JsonProperty("paymentId")]
	public string? PaymentId { get; set; }

	[JsonProperty("launchPayPalApp")]
	public bool? LaunchPayPalApp { get; set; }
}
