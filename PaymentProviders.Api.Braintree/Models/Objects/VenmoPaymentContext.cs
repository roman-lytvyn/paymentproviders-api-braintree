using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>VenmoPaymentContext</c> type.</summary>
public class VenmoPaymentContext
{
	[JsonProperty("id")]
	public string? Id { get; set; }

	[JsonProperty("merchantId")]
	public string? MerchantId { get; set; }

	[JsonProperty("intent")]
	public string? Intent { get; set; }

	[JsonProperty("createdAt")]
	public string? CreatedAt { get; set; }

	[JsonProperty("updatedAt")]
	public string? UpdatedAt { get; set; }

	[JsonProperty("status")]
	public string? Status { get; set; }

	[JsonProperty("environment")]
	public string? Environment { get; set; }

	[JsonProperty("isFinalAmount")]
	public bool? IsFinalAmount { get; set; }

	[JsonProperty("expiresAt")]
	public string? ExpiresAt { get; set; }

	[JsonProperty("paymentMethodId")]
	public string? PaymentMethodId { get; set; }

	[JsonProperty("clientSDKMetadata")]
	public ClientSDKMetadata? ClientSDKMetadata { get; set; }

	[JsonProperty("paymentMethodUsage")]
	public string? PaymentMethodUsage { get; set; }

	[JsonProperty("customerClient")]
	public string? CustomerClient { get; set; }

	[JsonProperty("merchantProfileId")]
	public string? MerchantProfileId { get; set; }

	[JsonProperty("parentPaymentContextId")]
	public string? ParentPaymentContextId { get; set; }

	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("payerInfo")]
	public VenmoPayerInfo? PayerInfo { get; set; }

	[JsonProperty("paysheetDetails")]
	public VenmoPaysheetDetails? PaysheetDetails { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("venmoRiskCorrelationId")]
	public string? VenmoRiskCorrelationId { get; set; }

	[JsonProperty("appSwitchContext")]
	public VenmoAppSwitchContext? AppSwitchContext { get; set; }
}
