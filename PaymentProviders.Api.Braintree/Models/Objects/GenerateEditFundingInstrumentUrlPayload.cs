using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>GenerateEditFundingInstrumentUrlPayload</c> type.</summary>
public class GenerateEditFundingInstrumentUrlPayload
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("billingAgreementToken")]
	public string? BillingAgreementToken { get; set; }

	[JsonProperty("approvalUrl")]
	public string? ApprovalUrl { get; set; }
}
