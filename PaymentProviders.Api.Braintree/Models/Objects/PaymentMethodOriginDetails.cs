using Newtonsoft.Json;

namespace PaymentProviders.Api.Braintree.Models;

/// <summary>The <c>PaymentMethodOriginDetails</c> union: <see cref="TypeName"/> says which type came back.</summary>
public class PaymentMethodOriginDetails
{
	/// <summary>Name of the type that came back.</summary>
	[JsonProperty("__typename")]
	public string? TypeName { get; set; }

	[JsonProperty("paymentInstrumentName")]
	public string? PaymentInstrumentName { get; set; }

	[JsonProperty("bin")]
	public string? Bin { get; set; }

	[JsonProperty("merchantTokenIdentifier")]
	public string? MerchantTokenIdentifier { get; set; }

	[JsonProperty("dpanLastTwo")]
	public string? DpanLastTwo { get; set; }

	[JsonProperty("isDeviceToken")]
	public bool? IsDeviceToken { get; set; }

	[JsonProperty("last4")]
	public string? Last4 { get; set; }

	[JsonProperty("paymentAccountReference")]
	public string? PaymentAccountReference { get; set; }

	[JsonProperty("googleTransactionId")]
	public string? GoogleTransactionId { get; set; }

	[JsonProperty("containerId")]
	public string? ContainerId { get; set; }

	[JsonProperty("callId")]
	public string? CallId { get; set; }

	[JsonProperty("captureId")]
	public string? CaptureId { get; set; }

	[JsonProperty("customField")]
	public string? CustomField { get; set; }

	[JsonProperty("paymentId")]
	public string? PaymentId { get; set; }

	[JsonProperty("transactionFee")]
	public MonetaryAmount? TransactionFee { get; set; }

	[JsonProperty("blikAliases")]
	public List<LocalPaymentBlikAlias>? BlikAliases { get; set; }

	[JsonProperty("authorizationMode")]
	public string? AuthorizationMode { get; set; }

	[JsonProperty("pinVerified")]
	public bool? PinVerified { get; set; }

	[JsonProperty("inputMode")]
	public string? InputMode { get; set; }

	[JsonProperty("terminalId")]
	public string? TerminalId { get; set; }

	[JsonProperty("readerId")]
	public string? ReaderId { get; set; }

	[JsonProperty("storeId")]
	public string? StoreId { get; set; }

	[JsonProperty("applicationPreferredName")]
	public string? ApplicationPreferredName { get; set; }

	[JsonProperty("applicationIdentifier")]
	public string? ApplicationIdentifier { get; set; }

	[JsonProperty("terminalVerificationResult")]
	public string? TerminalVerificationResult { get; set; }

	[JsonProperty("cardSequenceNumber")]
	public string? CardSequenceNumber { get; set; }

	[JsonProperty("applicationInterchangeProfile")]
	public string? ApplicationInterchangeProfile { get; set; }

	[JsonProperty("terminalTransactionDate")]
	public string? TerminalTransactionDate { get; set; }

	[JsonProperty("terminalTransactionType")]
	public string? TerminalTransactionType { get; set; }

	[JsonProperty("cashbackAmount")]
	public string? CashbackAmount { get; set; }

	[JsonProperty("applicationUsageControl")]
	public string? ApplicationUsageControl { get; set; }

	[JsonProperty("terminalCountryCode")]
	public string? TerminalCountryCode { get; set; }

	[JsonProperty("applicationCryptogram")]
	public string? ApplicationCryptogram { get; set; }

	[JsonProperty("cryptogramInformationData")]
	public string? CryptogramInformationData { get; set; }

	[JsonProperty("cardholderVerificationMethodResults")]
	public string? CardholderVerificationMethodResults { get; set; }

	[JsonProperty("applicationTransactionCounter")]
	public string? ApplicationTransactionCounter { get; set; }

	[JsonProperty("unpredictableNumber")]
	public string? UnpredictableNumber { get; set; }

	[JsonProperty("issuerActionCodeDefault")]
	public string? IssuerActionCodeDefault { get; set; }

	[JsonProperty("issuerActionCodeDenial")]
	public string? IssuerActionCodeDenial { get; set; }

	[JsonProperty("issuerActionCodeOnline")]
	public string? IssuerActionCodeOnline { get; set; }
}
