using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>ClientConfiguration</c> type.</summary>
public class ClientConfiguration
{
	[JsonProperty("applePay")]
	public ApplePayConfiguration? ApplePay { get; set; }

	[JsonProperty("applePayWeb")]
	public ApplePayWebConfiguration? ApplePayWeb { get; set; }

	[JsonProperty("assetsUrl")]
	public string? AssetsUrl { get; set; }

	[JsonProperty("creditCard")]
	public CreditCardConfiguration? CreditCard { get; set; }

	[JsonProperty("environment")]
	public string? Environment { get; set; }

	[JsonProperty("fastlane")]
	public FastlaneConfiguration? Fastlane { get; set; }

	[JsonProperty("fraudProvider")]
	public FraudProviderConfiguration? FraudProvider { get; set; }

	[JsonProperty("googlePay")]
	public GooglePayConfiguration? GooglePay { get; set; }

	[JsonProperty("masterpass")]
	public MasterpassConfiguration? Masterpass { get; set; }

	[JsonProperty("merchantId")]
	public string? MerchantId { get; set; }

	[JsonProperty("paypal")]
	public PayPalConfiguration? Paypal { get; set; }

	[JsonProperty("unionPay")]
	public UnionPayConfiguration? UnionPay { get; set; }

	[JsonProperty("usBankAccount")]
	public UsBankAccountConfiguration? UsBankAccount { get; set; }

	[JsonProperty("venmo")]
	public VenmoConfiguration? Venmo { get; set; }

	[JsonProperty("metaCheckout")]
	public MetaCheckoutConfiguration? MetaCheckout { get; set; }

	[JsonProperty("challenges")]
	public List<string>? Challenges { get; set; }

	[JsonProperty("openBanking")]
	public OpenBankingConfiguration? OpenBanking { get; set; }
}
