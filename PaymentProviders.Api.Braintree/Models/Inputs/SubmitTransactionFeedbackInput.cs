using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>SubmitTransactionFeedbackInput</c> input.</summary>
public class SubmitTransactionFeedbackInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("riskDataId")]
	public string? RiskDataId { get; set; }

	[JsonProperty("externalTransactionId")]
	public string? ExternalTransactionId { get; set; }

	[JsonProperty("externalPaymentResponse")]
	public ExternalPaymentResponseInput? ExternalPaymentResponse { get; set; }

	[JsonProperty("externalProcessorResponse")]
	public ExternalProcessorResponseInput? ExternalProcessorResponse { get; set; }
}
