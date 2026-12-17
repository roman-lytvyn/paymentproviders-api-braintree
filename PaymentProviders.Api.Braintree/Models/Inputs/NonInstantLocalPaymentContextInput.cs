using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>NonInstantLocalPaymentContextInput</c> input.</summary>
public class NonInstantLocalPaymentContextInput
{
	[JsonProperty("orderId")]
	public string? OrderId { get; set; }

	[JsonProperty("amount")]
	public MonetaryAmountInput? Amount { get; set; }

	[JsonProperty("type")]
	public string? Type { get; set; }

	[JsonProperty("countryCode")]
	public string? CountryCode { get; set; }

	[JsonProperty("locale")]
	public string? Locale { get; set; }

	[JsonProperty("returnUrl")]
	public string? ReturnUrl { get; set; }

	[JsonProperty("cancelUrl")]
	public string? CancelUrl { get; set; }

	[JsonProperty("merchantAccountId")]
	public string? MerchantAccountId { get; set; }

	[JsonProperty("payerInfo")]
	public LocalPaymentPayerInfoInput? PayerInfo { get; set; }

	[JsonProperty("expiryDate")]
	public string? ExpiryDate { get; set; }
}
