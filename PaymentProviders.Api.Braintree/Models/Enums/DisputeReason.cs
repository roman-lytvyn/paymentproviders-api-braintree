namespace PaymentProviders.Api.Braintree.Models;

/// <summary>Values of the <c>DisputeReason</c> enum.</summary>
public static class DisputeReason
{
	public const string CancelledRecurringTransaction = "CANCELLED_RECURRING_TRANSACTION";

	public const string CreditNotProcessed = "CREDIT_NOT_PROCESSED";

	public const string Duplicate = "DUPLICATE";

	public const string Fraud = "FRAUD";

	public const string General = "GENERAL";

	public const string InvalidAccount = "INVALID_ACCOUNT";

	public const string NotRecognized = "NOT_RECOGNIZED";

	public const string ProductNotReceived = "PRODUCT_NOT_RECEIVED";

	public const string ProductUnsatisfactory = "PRODUCT_UNSATISFACTORY";

	public const string Retrieval = "RETRIEVAL";

	public const string TransactionAmountDiffers = "TRANSACTION_AMOUNT_DIFFERS";
}
