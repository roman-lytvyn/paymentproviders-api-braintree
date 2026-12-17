using System.Xml.Linq;

namespace PaymentProviders.Api.Braintree;

/// <summary>Common part of everything a webhook notification can be about.</summary>
public abstract class BraintreeWebhookSubject
{
	/// <summary>The element the values were read from, for anything not covered by a property.</summary>
	public XElement Xml { get; protected set; } = null!;
}

/// <summary>A transaction in a webhook (<c>transaction_*</c>, <c>refund_failed</c>, nested in subscriptions and local payments).</summary>
public class BraintreeWebhookTransaction : BraintreeWebhookSubject
{
	public string? Id { get; set; }
	/// <summary>For example <c>settled</c>, <c>settlement_declined</c> or <c>submitted_for_settlement</c>.</summary>
	public string? Status { get; set; }
	public string? Type { get; set; }
	public decimal? Amount { get; set; }
	public string? CurrencyIsoCode { get; set; }
	public string? OrderId { get; set; }
	public string? MerchantAccountId { get; set; }
	public string? CustomerId { get; set; }
	public string? PaymentMethodToken { get; set; }
	public string? SubscriptionId { get; set; }
	public string? PlanId { get; set; }
	public string? RetriedTransactionId { get; set; }
	public string? RefundedTransactionId { get; set; }
	public string? DisbursementDate { get; set; }
	public DateTimeOffset? CreatedAt { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }

	internal static BraintreeWebhookTransaction Read(XElement e) => new()
	{
		Xml = e,
		Id = e.Text("id"),
		Status = e.Text("status"),
		Type = e.Text("type"),
		Amount = e.Decimal("amount"),
		CurrencyIsoCode = e.Text("currency-iso-code"),
		OrderId = e.Text("order-id"),
		MerchantAccountId = e.Text("merchant-account-id"),
		CustomerId = e.Child("customer").Text("id") ?? e.Text("customer-id"),
		PaymentMethodToken = e.Text("payment-method-token") ?? e.Child("credit-card").Text("token"),
		SubscriptionId = e.Text("subscription-id") ?? e.Child("subscription").Text("id"),
		PlanId = e.Text("plan-id"),
		RetriedTransactionId = e.Text("retried-transaction-id"),
		RefundedTransactionId = e.Text("refunded-transaction-id"),
		DisbursementDate = e.Child("disbursement-details").Text("disbursement-date"),
		CreatedAt = e.Time("created-at"),
		UpdatedAt = e.Time("updated-at")
	};
}

/// <summary>The outcome of a manual review of a transaction (<c>transaction_reviewed</c>).</summary>
public class BraintreeWebhookTransactionReview : BraintreeWebhookSubject
{
	public string? TransactionId { get; set; }
	public string? Decision { get; set; }
	public string? ReviewerEmail { get; set; }
	public string? ReviewerNote { get; set; }
	public DateTimeOffset? ReviewedTime { get; set; }

	internal static BraintreeWebhookTransactionReview Read(XElement e) => new()
	{
		Xml = e,
		TransactionId = e.Text("transaction-id"),
		Decision = e.Text("decision"),
		ReviewerEmail = e.Text("reviewer-email"),
		ReviewerNote = e.Text("reviewer-note"),
		ReviewedTime = e.Time("reviewed-time")
	};
}

/// <summary>A payout to the merchant's bank account (<c>disbursement</c>, <c>disbursement_exception</c>).</summary>
public class BraintreeWebhookDisbursement : BraintreeWebhookSubject
{
	public string? Id { get; set; }
	public decimal? Amount { get; set; }
	public string? DisbursementDate { get; set; }
	public bool? Success { get; set; }
	public bool? Retry { get; set; }
	public string? ExceptionMessage { get; set; }
	public string? FollowUpAction { get; set; }
	public string? MerchantAccountId { get; set; }
	public List<string> TransactionIds { get; set; } = [];

	internal static BraintreeWebhookDisbursement Read(XElement e) => new()
	{
		Xml = e,
		Id = e.Text("id"),
		Amount = e.Decimal("amount"),
		DisbursementDate = e.Text("disbursement-date"),
		Success = e.Bool("success"),
		Retry = e.Bool("retry"),
		ExceptionMessage = e.Text("exception-message"),
		FollowUpAction = e.Text("follow-up-action"),
		MerchantAccountId = e.Child("merchant-account").Text("id"),
		TransactionIds = e.Items("transaction-ids")
	};
}

/// <summary>One step of the history of a dispute.</summary>
public class BraintreeWebhookDisputeStatus
{
	public string? Status { get; set; }
	public DateTimeOffset? Timestamp { get; set; }
	public string? EffectiveDate { get; set; }

	internal static BraintreeWebhookDisputeStatus Read(XElement e) => new()
	{
		Status = e.Text("status"),
		Timestamp = e.Time("timestamp"),
		EffectiveDate = e.Text("effective-date")
	};
}

/// <summary>A chargeback or other dispute (<c>dispute_*</c>).</summary>
public class BraintreeWebhookDispute : BraintreeWebhookSubject
{
	public string? Id { get; set; }
	public string? CaseNumber { get; set; }
	public string? Kind { get; set; }
	/// <summary>For example <c>open</c>, <c>disputed</c>, <c>accepted</c>, <c>won</c>, <c>lost</c>.</summary>
	public string? Status { get; set; }
	public string? Reason { get; set; }
	public string? ReasonCode { get; set; }
	public string? ReasonDescription { get; set; }
	public decimal? Amount { get; set; }
	public decimal? AmountDisputed { get; set; }
	public decimal? AmountWon { get; set; }
	public string? CurrencyIsoCode { get; set; }
	public string? MerchantAccountId { get; set; }
	public string? TransactionId { get; set; }
	public bool? EvidenceSubmittable { get; set; }
	public string? DateOpened { get; set; }
	public string? DateWon { get; set; }
	public string? ReceivedDate { get; set; }
	public string? ReplyByDate { get; set; }
	public DateTimeOffset? ResponseDeadline { get; set; }
	public DateTimeOffset? CreatedAt { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }
	public List<BraintreeWebhookDisputeStatus> StatusHistory { get; set; } = [];

	internal static BraintreeWebhookDispute Read(XElement e) => new()
	{
		Xml = e,
		Id = e.Text("id"),
		CaseNumber = e.Text("case-number"),
		Kind = e.Text("kind"),
		Status = e.Text("status"),
		Reason = e.Text("reason"),
		ReasonCode = e.Text("reason-code"),
		ReasonDescription = e.Text("reason-description"),
		Amount = e.Decimal("amount"),
		AmountDisputed = e.Decimal("amount-disputed"),
		AmountWon = e.Decimal("amount-won"),
		CurrencyIsoCode = e.Text("currency-iso-code"),
		MerchantAccountId = e.Text("merchant-account-id"),
		TransactionId = e.Child("transaction").Text("id"),
		EvidenceSubmittable = e.Bool("evidence-submittable"),
		DateOpened = e.Text("date-opened"),
		DateWon = e.Text("date-won"),
		ReceivedDate = e.Text("received-date"),
		ReplyByDate = e.Text("reply-by-date"),
		ResponseDeadline = e.Time("response-deadline"),
		CreatedAt = e.Time("created-at"),
		UpdatedAt = e.Time("updated-at"),
		StatusHistory = e.List("status-history", BraintreeWebhookDisputeStatus.Read)
	};
}

/// <summary>A subscription (<c>subscription_*</c>).</summary>
public class BraintreeWebhookSubscription : BraintreeWebhookSubject
{
	public string? Id { get; set; }
	/// <summary>For example <c>Active</c>, <c>Past Due</c>, <c>Canceled</c>.</summary>
	public string? Status { get; set; }
	public string? PlanId { get; set; }
	public string? MerchantAccountId { get; set; }
	public string? PaymentMethodToken { get; set; }
	public decimal? Price { get; set; }
	public decimal? Balance { get; set; }
	public decimal? NextBillAmount { get; set; }
	public int? CurrentBillingCycle { get; set; }
	public int? NumberOfBillingCycles { get; set; }
	public int? FailureCount { get; set; }
	public int? DaysPastDue { get; set; }
	public bool? NeverExpires { get; set; }
	public bool? TrialPeriod { get; set; }
	public string? FirstBillingDate { get; set; }
	public string? NextBillingDate { get; set; }
	public string? BillingPeriodStartDate { get; set; }
	public string? BillingPeriodEndDate { get; set; }
	public string? PaidThroughDate { get; set; }
	public DateTimeOffset? CreatedAt { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }
	/// <summary>Charges of the subscription, newest first.</summary>
	public List<BraintreeWebhookTransaction> Transactions { get; set; } = [];

	internal static BraintreeWebhookSubscription Read(XElement e) => new()
	{
		Xml = e,
		Id = e.Text("id"),
		Status = e.Text("status"),
		PlanId = e.Text("plan-id"),
		MerchantAccountId = e.Text("merchant-account-id"),
		PaymentMethodToken = e.Text("payment-method-token"),
		Price = e.Decimal("price"),
		Balance = e.Decimal("balance"),
		NextBillAmount = e.Decimal("next-bill-amount"),
		CurrentBillingCycle = e.Int("current-billing-cycle"),
		NumberOfBillingCycles = e.Int("number-of-billing-cycles"),
		FailureCount = e.Int("failure-count"),
		DaysPastDue = e.Int("days-past-due"),
		NeverExpires = e.Bool("never-expires"),
		TrialPeriod = e.Bool("trial-period"),
		FirstBillingDate = e.Text("first-billing-date"),
		NextBillingDate = e.Text("next-billing-date"),
		BillingPeriodStartDate = e.Text("billing-period-start-date"),
		BillingPeriodEndDate = e.Text("billing-period-end-date"),
		PaidThroughDate = e.Text("paid-through-date"),
		CreatedAt = e.Time("created-at"),
		UpdatedAt = e.Time("updated-at"),
		Transactions = e.List("transactions", BraintreeWebhookTransaction.Read)
	};
}

/// <summary>A merchant account of a marketplace (<c>sub_merchant_account_*</c>).</summary>
public class BraintreeWebhookMerchantAccount : BraintreeWebhookSubject
{
	public string? Id { get; set; }
	public string? Status { get; set; }
	public string? MasterMerchantAccountId { get; set; }
	public string? MasterMerchantAccountStatus { get; set; }

	internal static BraintreeWebhookMerchantAccount Read(XElement e) => new()
	{
		Xml = e,
		Id = e.Text("id"),
		Status = e.Text("status"),
		MasterMerchantAccountId = e.Child("master-merchant-account").Text("id"),
		MasterMerchantAccountStatus = e.Child("master-merchant-account").Text("status")
	};
}

/// <summary>A merchant connected through a partner (<c>partner_merchant_*</c>).</summary>
public class BraintreeWebhookPartnerMerchant : BraintreeWebhookSubject
{
	public string? PartnerMerchantId { get; set; }
	public string? MerchantPublicId { get; set; }
	public string? PublicKey { get; set; }
	public string? PrivateKey { get; set; }
	public string? ClientSideEncryptionKey { get; set; }

	internal static BraintreeWebhookPartnerMerchant Read(XElement e) => new()
	{
		Xml = e,
		PartnerMerchantId = e.Text("partner-merchant-id"),
		MerchantPublicId = e.Text("merchant-public-id"),
		PublicKey = e.Text("public-key"),
		PrivateKey = e.Text("private-key"),
		ClientSideEncryptionKey = e.Text("client-side-encryption-key")
	};
}

/// <summary>A connected merchant changed state (<c>connected_merchant_status_transitioned</c>, <c>connected_merchant_paypal_status_changed</c>).</summary>
public class BraintreeWebhookConnectedMerchant : BraintreeWebhookSubject
{
	public string? OAuthApplicationClientId { get; set; }
	public string? MerchantPublicId { get; set; }
	/// <summary>The new status, set for <c>connected_merchant_status_transitioned</c>.</summary>
	public string? Status { get; set; }
	/// <summary>Link or unlink, set for <c>connected_merchant_paypal_status_changed</c>.</summary>
	public string? Action { get; set; }

	internal static BraintreeWebhookConnectedMerchant Read(XElement e) => new()
	{
		Xml = e,
		OAuthApplicationClientId = e.Text("oauth-application-client-id"),
		MerchantPublicId = e.Text("merchant-public-id"),
		Status = e.Text("status"),
		Action = e.Text("action")
	};
}

/// <summary>A merchant revoked an OAuth application's access (<c>oauth_access_revoked</c>).</summary>
public class BraintreeWebhookOAuthAccessRevocation : BraintreeWebhookSubject
{
	public string? MerchantId { get; set; }
	public string? OAuthApplicationClientId { get; set; }

	internal static BraintreeWebhookOAuthAccessRevocation Read(XElement e) => new()
	{
		Xml = e,
		MerchantId = e.Text("merchant-id"),
		OAuthApplicationClientId = e.Text("oauth-application-client-id")
	};
}

/// <summary>Daily report of card updates (<c>account_updater_daily_report</c>).</summary>
public class BraintreeWebhookAccountUpdaterReport : BraintreeWebhookSubject
{
	public string? ReportDate { get; set; }
	public string? ReportUrl { get; set; }

	internal static BraintreeWebhookAccountUpdaterReport Read(XElement e) => new()
	{
		Xml = e,
		ReportDate = e.Text("report-date"),
		ReportUrl = e.Text("report-url")
	};
}

/// <summary>A payment method shared between merchants changed (<c>grantor_updated_granted_payment_method</c>, <c>recipient_updated_granted_payment_method</c>).</summary>
public class BraintreeWebhookGrantedPaymentMethodUpdate : BraintreeWebhookSubject
{
	public string? GrantOwnerMerchantId { get; set; }
	public string? GrantRecipientMerchantId { get; set; }
	public string? Token { get; set; }
	public string? Nonce { get; set; }
	public List<string> UpdatedFields { get; set; } = [];

	internal static BraintreeWebhookGrantedPaymentMethodUpdate Read(XElement e) => new()
	{
		Xml = e,
		GrantOwnerMerchantId = e.Text("grant-owner-merchant-id"),
		GrantRecipientMerchantId = e.Text("grant-recipient-merchant-id"),
		Token = e.Text("token"),
		Nonce = e.Child("payment-method-nonce").Text("nonce"),
		UpdatedFields = e.Items("updated-fields")
	};
}

/// <summary>A stored payment method (<c>payment_method_revoked_by_customer</c>, <c>granted_payment_method_revoked</c>).</summary>
public class BraintreeWebhookPaymentMethod : BraintreeWebhookSubject
{
	/// <summary>The kind of payment method, the name of the XML element: <c>paypal-account</c>, <c>venmo-account</c>, …</summary>
	public string Type { get; set; } = "";
	public string? Token { get; set; }
	public string? CustomerId { get; set; }
	public string? GlobalId { get; set; }
	public string? Email { get; set; }
	public string? Username { get; set; }
	public bool? IsDefault { get; set; }
	public DateTimeOffset? CreatedAt { get; set; }
	public DateTimeOffset? UpdatedAt { get; set; }
	public DateTimeOffset? RevokedAt { get; set; }

	internal static BraintreeWebhookPaymentMethod Read(XElement e) => new()
	{
		Xml = e,
		Type = e.Name.LocalName,
		Token = e.Text("token"),
		CustomerId = e.Text("customer-id"),
		GlobalId = e.Text("global-id"),
		Email = e.Text("email"),
		Username = e.Text("username"),
		IsDefault = e.Bool("default"),
		CreatedAt = e.Time("created-at"),
		UpdatedAt = e.Time("updated-at"),
		RevokedAt = e.Time("revoked-at")
	};
}

/// <summary>A customer changed their data on a wallet (<c>payment_method_customer_data_updated</c>).</summary>
public class BraintreeWebhookPaymentMethodCustomerDataUpdate : BraintreeWebhookSubject
{
	public string? Token { get; set; }
	public DateTimeOffset? DateTimeUpdated { get; set; }
	public BraintreeWebhookPaymentMethod? PaymentMethod { get; set; }
	public List<string> FieldsUpdated { get; set; } = [];
	public string? FirstName { get; set; }
	public string? LastName { get; set; }
	public string? Email { get; set; }
	public string? PhoneNumber { get; set; }
	public string? Username { get; set; }

	internal static BraintreeWebhookPaymentMethodCustomerDataUpdate Read(XElement e)
	{
		var data = e.Child("enriched-customer-data");
		var profile = data.Child("profile-data");
		var method = e.Child("payment-method")?.Elements().FirstOrDefault();

		return new()
		{
			Xml = e,
			Token = e.Text("token"),
			DateTimeUpdated = e.Time("datetime-updated"),
			PaymentMethod = method is null ? null : BraintreeWebhookPaymentMethod.Read(method),
			FieldsUpdated = data.Items("fields-updated"),
			FirstName = profile.Text("first-name"),
			LastName = profile.Text("last-name"),
			Email = profile.Text("email"),
			PhoneNumber = profile.Text("phone-number"),
			Username = profile.Text("username")
		};
	}
}

/// <summary>A local payment method event (<c>local_payment_*</c>).</summary>
public class BraintreeWebhookLocalPayment : BraintreeWebhookSubject
{
	public string? PaymentId { get; set; }
	public string? PaymentContextId { get; set; }
	public string? PayerId { get; set; }
	public string? PayerName { get; set; }
	public string? Bic { get; set; }
	public string? IbanLastChars { get; set; }
	public string? PaymentMethodNonce { get; set; }
	public BraintreeWebhookTransaction? Transaction { get; set; }

	internal static BraintreeWebhookLocalPayment Read(XElement e)
	{
		var transaction = e.Child("transaction");

		return new()
		{
			Xml = e,
			PaymentId = e.Text("payment-id"),
			PaymentContextId = e.Text("payment-context-id"),
			PayerId = e.Text("payer-id"),
			PayerName = e.Text("payer-name"),
			Bic = e.Text("bic"),
			IbanLastChars = e.Text("iban-last-chars"),
			PaymentMethodNonce = e.Text("payment-method-nonce"),
			Transaction = transaction is null ? null : BraintreeWebhookTransaction.Read(transaction)
		};
	}
}

/// <summary>One validation error Braintree reports in a failed notification.</summary>
public class BraintreeWebhookError
{
	public string? Code { get; set; }
	public string? Message { get; set; }
	public string? Attribute { get; set; }

	internal static BraintreeWebhookError Read(XElement e) => new()
	{
		Code = e.Text("code"),
		Message = e.Text("message"),
		Attribute = e.Text("attribute")
	};
}
