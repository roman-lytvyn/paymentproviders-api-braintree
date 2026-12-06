using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreatePayPalBillingAgreementPayload</c> type.</summary>
public class CreatePayPalBillingAgreementPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("billingAgreementToken")]
	public string? BillingAgreementToken { get; set; }

	[JsonProperty("approvalUrl")]
	public string? ApprovalUrl { get; set; }

	[JsonProperty("launchPayPalApp")]
	public bool? LaunchPayPalApp { get; set; }
}
