using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>CreateVenmoPaymentContextInput</c> input.</summary>
public class CreateVenmoPaymentContextInput
{
	[JsonProperty("clientMutationId")]
	public string? ClientMutationId { get; set; }

	[JsonProperty("intent")]
	public string? Intent { get; set; }

	[JsonProperty("paymentMethodUsage")]
	public string? PaymentMethodUsage { get; set; }

	[JsonProperty("customerClient")]
	public string? CustomerClient { get; set; }

	[JsonProperty("merchantProfileId")]
	public string? MerchantProfileId { get; set; }

	[JsonProperty("displayName")]
	public string? DisplayName { get; set; }

	[JsonProperty("paysheetDetails")]
	public VenmoPaysheetDetailsInput? PaysheetDetails { get; set; }

	[JsonProperty("isFinalAmount")]
	public bool? IsFinalAmount { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("venmoRiskCorrelationId")]
	public string? VenmoRiskCorrelationId { get; set; }

	[JsonProperty("appSwitchContext")]
	public VenmoAppSwitchContextInput? AppSwitchContext { get; set; }
}
