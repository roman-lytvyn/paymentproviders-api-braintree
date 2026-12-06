using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>Dispute</c> type.</summary>
public class Dispute
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("amountDisputed")]
	public MonetaryAmount? AmountDisputed { get; set; }

	[JsonProperty("amountWon")]
	public MonetaryAmount? AmountWon { get; set; }

	[JsonProperty("caseNumber")]
	public string? CaseNumber { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("receivedDate")]
	public string? ReceivedDate { get; set; }

	[JsonProperty("referenceNumber")]
	public string? ReferenceNumber { get; set; }

	[JsonProperty("responseDeadline")]
	public string? ResponseDeadline { get; set; }

	[JsonProperty("replyByDate")]
	public string? ReplyByDate { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("evidence")]
	public List<DisputeEvidence>? Evidence { get; set; }

	[JsonProperty("originalDispute")]
	public Dispute? OriginalDispute { get; set; }

	[JsonProperty("processorResponse")]
	public DisputeProcessorResponse? ProcessorResponse { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("statusHistory")]
	public List<DisputeStatusEvent>? StatusHistory { get; set; }

	[JsonProperty("transaction")]
	public Transaction? Transaction { get; set; }

	[JsonProperty("protectionLevel")]
	public string? ProtectionLevel { get; set; }

	[JsonProperty("preDisputeProgram")]
	public string? PreDisputeProgram { get; set; }

	[JsonProperty("remainingFileEvidenceStorage")]
	public long? RemainingFileEvidenceStorage { get; set; }
}
