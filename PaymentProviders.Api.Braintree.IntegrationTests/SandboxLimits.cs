namespace PaymentProviders.Api.Braintree.IntegrationTests;

/// <summary>Operations no test can carry out successfully in the sandbox as it is set up, each with the reason.</summary>
public static class SandboxLimits
{
	private const string Reader = "Needs a physical in-store reader paired with the account.";
	private const string Partner = "Needs a partner (OAuth) account, which a plain sandbox merchant is not.";
	private const string Wallet = "Needs a payment token produced by the buyer's wallet in a browser or app.";

	public static IReadOnlyDictionary<string, string> Reasons { get; } = new Dictionary<string, string>
	{
		["mutation createOAuthClientSecret"] = Partner,
		["mutation disableOAuthClientSecret"] = Partner,
		["mutation deleteOAuthClientSecret"] = Partner,
		["mutation tokenizeApplePayCard"] = Wallet,
		["mutation createApplePayWebSession"] = "Needs a domain that serves Apple's verification file.",
		["mutation registerApplePayDomains"] = "Needs a domain that serves Apple's verification file.",
		["mutation unregisterApplePayDomain"] = "Needs a domain that serves Apple's verification file.",
		["mutation tokenizeMagstripeCard"] = Reader,
		["mutation tokenizeEmvCard"] = Reader,
		["mutation authorizeInStoreCreditCard"] = Reader,
		["mutation chargeInStoreCreditCard"] = Reader,
		["mutation refundInStoreCreditCard"] = Reader,
		["mutation reverseEmvTransaction"] = Reader,
		["mutation updateEmvCaptureData"] = Reader,
		["mutation pairInStoreReader"] = Reader,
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
		["mutation createDisputeFileEvidence"] = "Needs an open dispute, which the sandbox raises only for special card amounts and after a delay.",
		["mutation createDisputeTextEvidence"] = "Needs an open dispute.",
		["mutation deleteDisputeEvidence"] = "Needs an open dispute with evidence.",
		["mutation acceptDispute"] = "Needs an open dispute.",
		["mutation finalizeDispute"] = "Needs an open dispute.",
		["mutation submitDisputeFeedback"] = "Needs an open dispute.",
		["query report.paymentLevelFees"] = "Needs a processed day with fee data."
	};
}
