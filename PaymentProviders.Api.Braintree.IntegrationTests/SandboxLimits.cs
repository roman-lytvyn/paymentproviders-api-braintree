namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>
/// Operations no test can carry out successfully in the sandbox as it is set up, each with the reason Braintree gave
/// when the tests called it.
/// </summary>
public static class SandboxLimits
{
	private const string Reader = "No in-store reader is paired with the sandbox merchant (Braintree answers \"Reader not found.\") and the operation needs real reader hardware.";
	private const string NotAccessible = "Braintree answers that the field is not accessible with the provided authentication credentials; it is reserved for other key types.";
	private const string Unauthorized = "Braintree answers \"You are unauthorized to perform this action.\"; the keys of a plain sandbox merchant lack the permission.";
	private const string NoPayPal = "The sandbox merchant has no PayPal account linked; Braintree answers that the merchant account was not found or has no PayPal access token.";
	private const string SingleUseToken = "Needs a single-use payment method produced by the buyer's wallet; Braintree answers \"Unknown or expired single-use payment method.\"";
	private const string NoUsBank = "US bank accounts are not enabled for the sandbox merchant; Braintree answers that the bank account is not accepted by the merchant account.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		["query clientConfiguration"] = NotAccessible,
		["mutation createUniversalAccessToken"] = NotAccessible,
		["mutation createBillingAgreementJwt"] = NotAccessible,
		["mutation createOAuthClientSecret"] = Unauthorized,
		["mutation disableOAuthClientSecret"] = Unauthorized,
		["mutation deleteOAuthClientSecret"] = Unauthorized,
		["mutation generateExchangeRateQuote"] = Unauthorized,
		["query businessAccountCreationRequests"] = Unauthorized,
		["mutation partialCaptureTransaction"] = Unauthorized,
		["mutation refundCreditCard"] = Unauthorized,
		["mutation evaluateTransactionRisk"] = Unauthorized,
		["mutation submitTransactionFeedback"] = Unauthorized,
		["mutation submitDisputeFeedback"] = Unauthorized,
		["mutation createApplePayWebSession"] = "Braintree answers that the validation URL is invalid for the sandbox; a session needs an iTunes Connect sandbox tester account and a domain Apple has verified.",
		["mutation createDisputeFileEvidence"] = "Braintree answers \"INTERNAL: An internal error occurred.\" for every multipart upload tried (PNG and PDF, each file category, current and older API versions).",
		["mutation updateTransactionAmount"] = "Braintree answers \"Transaction is not eligible for adjustment.\" for a sandbox authorization.",
		["mutation updateCustomFields"] = "Custom fields must first be defined in the control panel; Braintree answers \"Custom field is invalid\".",
		["mutation createTransactionPackageTracking"] = "Braintree answers \"Shipment Tracking is not supported for this type of transaction.\"",
		["mutation createOfflineDeclinedTransaction"] = "Needs an EMV payment method from a reader; Braintree answers \"Cannot create offline decline without EMV payment method.\"",
		["mutation performThreeDSecureLookup"] = "Needs a 3-D Secure payment method nonce from the buyer's browser; Braintree answers \"Payment method nonce not found\".",
		["mutation createTransactionRiskContext"] = "Needs a PayPal risk context of a PayPal merchant account; Braintree answers \"Merchant account not found\".",
		["mutation chargeRecurringBillingSubscription"] = "A retry charge needs a subscription in Past Due status, which the sandbox does not produce; Braintree answers \"Subscription status must be Past Due in order to retry.\"",
		["mutation authorizeVenmoAccount"] = SingleUseToken,
		["mutation chargeVenmoAccount"] = SingleUseToken,
		["mutation authorizePayPalAccount"] = SingleUseToken,
		["mutation chargePayPalAccount"] = SingleUseToken,
		["mutation createPayPalOneTimePayment"] = NoPayPal,
		["mutation createPayPalBillingAgreement"] = NoPayPal,
		["query paypalOrderDetails"] = NoPayPal,
		["query paypalBillingAgreementDetails"] = NoPayPal,
		["mutation tokenizePayPalOneTimePayment"] = NoPayPal,
		["mutation tokenizePayPalBillingAgreement"] = NoPayPal,
		["mutation updatePayPalOneTimePayment"] = NoPayPal,
		["mutation generateEditFundingInstrumentUrl"] = NoPayPal,
		["mutation vaultPayPalBillingAgreement"] = NoPayPal,
		["mutation createLocalPaymentContext"] = "The sandbox merchant has no local payment method merchant account; Braintree answers \"Merchant account not found\".",
		["mutation createNonInstantLocalPaymentContext"] = "The sandbox merchant has no local payment method merchant account; Braintree answers \"Merchant account not found\".",
		["mutation verifyUsBankAccount"] = "A single-use US bank account cannot be verified, and the merchant cannot vault one: " + NoUsBank,
		["mutation vaultUsBankAccount"] = NoUsBank + " Network check verification is not enabled for the account either.",
		["mutation confirmMicroTransferAmounts"] = "Needs a pending micro-transfer verification, which the merchant cannot start: " + NoUsBank,
		["mutation chargeUsBankAccount"] = NoUsBank,
		["mutation refundUsBankAccount"] = Unauthorized,
		["mutation tokenizeMagstripeCard"] = Reader,
		["mutation tokenizeEmvCard"] = Reader,
		["mutation authorizeInStoreCreditCard"] = Reader,
		["mutation chargeInStoreCreditCard"] = Reader,
		["mutation refundInStoreCreditCard"] = Reader,
		["mutation reverseEmvTransaction"] = Reader,
		["mutation updateEmvCaptureData"] = Reader,
		["mutation pairInStoreReader"] = "Braintree answers \"User code not found.\"; the code is shown by a physical reader.",
		["mutation updateInStoreReader"] = Reader,
		["query pingInStoreReader"] = Reader,
		["mutation requestChargeFromInStoreReader"] = Reader,
		["mutation requestAuthorizeFromInStoreReader"] = Reader,
		["mutation requestCancelFromInStoreReader"] = Reader,
		["mutation requestRefundFromInStoreReader"] = Reader,
		["mutation requestVaultFromInStoreReader"] = Reader,
		["mutation requestTextDisplayFromInStoreReader"] = Reader,
		["mutation requestItemDisplayFromInStoreReader"] = Reader,
		["mutation requestFirmwareUpdateFromInStoreReader"] = Reader,
		["mutation requestSignaturePromptFromInStoreReader"] = Reader,
		["mutation requestConfirmationPromptFromInStoreReader"] = Reader,
		["mutation requestNonPciCardDataFromInStoreReader"] = Reader,
		["mutation requestAmountPromptFromInStoreReader"] = Reader,
		["mutation requestMultiChoiceSingleSelectPromptFromInStoreReader"] = Reader,
		["mutation requestTextPromptFromInStoreReader"] = Reader,
		["mutation requestPrintFromInStoreReader"] = Reader
	};

	/// <summary>Operations whose outcome depends on what the sandbox account holds.</summary>
	public static IReadOnlyDictionary<string, string> DependingOnData { get; } = new Dictionary<string, string>
	{
		["query report.paymentLevelFees"] = "Braintree answers \"No report exists because there are no transactions on that date.\" until a day with processed fee data exists."
	};
}
