using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>LocalPaymentContext</c> type.</summary>
public class LocalPaymentContext
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("legacyId")]
	public string? LegacyId { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("approvalUrl")]
	public string? ApprovalUrl { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmount? Amount { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("transactedAt")]
	public string? TransactedAt { get; set; }

	[JsonProperty("approvedAt")]
	public string? ApprovedAt { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }

	[JsonProperty("expiredAt")]
	public string? ExpiredAt { get; set; }

	[JsonProperty("paymentId")]
	public string? PaymentId { get; set; }

	[JsonProperty("orderId")]
	public string? OrderId { get; set; }
}
