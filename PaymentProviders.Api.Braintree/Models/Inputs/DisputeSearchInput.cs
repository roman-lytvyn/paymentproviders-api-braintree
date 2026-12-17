using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>DisputeSearchInput</c> input.</summary>
public class DisputeSearchInput
{
	[JsonProperty("id")]
	public SearchValueInput? Id { get; set; }

	[JsonProperty("status")]
	public SearchDisputeStatusInput? Status { get; set; }

	[JsonProperty("type")]
	public SearchDisputeTypeInput? Type { get; set; }

	[JsonProperty("reason")]
	public SearchDisputeReasonInput? Reason { get; set; }

	[JsonProperty("caseNumber")]
	public SearchTextInput? CaseNumber { get; set; }

	[JsonProperty("referenceNumber")]
	public SearchTextInput? ReferenceNumber { get; set; }

	[JsonProperty("amountDisputed")]
	public MonetaryAmountSearchInput? AmountDisputed { get; set; }

	[JsonProperty("amountWon")]
	public MonetaryAmountSearchInput? AmountWon { get; set; }

	[JsonProperty("receivedDate")]
	public SearchDateInput? ReceivedDate { get; set; }

	[JsonProperty("replyByDate")]
	public SearchDateInput? ReplyByDate { get; set; }

	[JsonProperty("effectiveDate")]
	public SearchDateInput? EffectiveDate { get; set; }

	[JsonProperty("transaction")]
	public DisputeTransactionSearchInput? Transaction { get; set; }

	[JsonProperty("protectionLevel")]
	public SearchDisputeProtectionLevelInput? ProtectionLevel { get; set; }

	[JsonProperty("preDisputeProgram")]
	public SearchPreDisputeProgramInput? PreDisputeProgram { get; set; }
}
