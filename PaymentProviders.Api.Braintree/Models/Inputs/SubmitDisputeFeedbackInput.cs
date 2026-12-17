using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SubmitDisputeFeedbackInput</c> input.</summary>
public class SubmitDisputeFeedbackInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("externalTransactionId")]
	public string? ExternalTransactionId { get; set; }

	[JsonProperty("amountDisputed")]
	public string? AmountDisputed { get; set; }

	[JsonProperty("disputeReason")]
	public string? DisputeReason { get; set; }

	[JsonProperty("disputeStatus")]
	public string? DisputeStatus { get; set; }

	[JsonProperty("disputeCreatedAt")]
	public string? DisputeCreatedAt { get; set; }
}
