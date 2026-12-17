using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Transaction operations.</summary>
public partial class TransactionsService
{
	private readonly BraintreeTransport _transport;

	internal TransactionsService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>authorizePaymentMethod</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> AuthorizePaymentMethodAsync(AuthorizePaymentMethodInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("authorizePaymentMethod", TransactionsDocuments.AuthorizePaymentMethod, TransactionsDocuments.AuthorizePaymentMethodSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>authorizeCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> AuthorizeCreditCardAsync(AuthorizeCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("authorizeCreditCard", TransactionsDocuments.AuthorizeCreditCard, TransactionsDocuments.AuthorizeCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>authorizeInStoreCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> AuthorizeInStoreCreditCardAsync(AuthorizeInStoreCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("authorizeInStoreCreditCard", TransactionsDocuments.AuthorizeInStoreCreditCard, TransactionsDocuments.AuthorizeInStoreCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>chargePaymentMethod</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ChargePaymentMethodAsync(ChargePaymentMethodInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("chargePaymentMethod", TransactionsDocuments.ChargePaymentMethod, TransactionsDocuments.ChargePaymentMethodSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>chargeCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ChargeCreditCardAsync(ChargeCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("chargeCreditCard", TransactionsDocuments.ChargeCreditCard, TransactionsDocuments.ChargeCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>chargeInStoreCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ChargeInStoreCreditCardAsync(ChargeInStoreCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("chargeInStoreCreditCard", TransactionsDocuments.ChargeInStoreCreditCard, TransactionsDocuments.ChargeInStoreCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>captureTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> CaptureTransactionAsync(CaptureTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("captureTransaction", TransactionsDocuments.CaptureTransaction, TransactionsDocuments.CaptureTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>partialCaptureTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<PartialCaptureTransactionPayload>> PartialCaptureTransactionAsync(PartialCaptureTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PartialCaptureTransactionPayload>("partialCaptureTransaction", TransactionsDocuments.PartialCaptureTransaction, TransactionsDocuments.PartialCaptureTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateEmvCaptureData</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> UpdateEmvCaptureDataAsync(UpdateEmvCaptureDataInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("updateEmvCaptureData", TransactionsDocuments.UpdateEmvCaptureData, TransactionsDocuments.UpdateEmvCaptureDataSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateTransactionAmount</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> UpdateTransactionAmountAsync(UpdateTransactionAmountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("updateTransactionAmount", TransactionsDocuments.UpdateTransactionAmount, TransactionsDocuments.UpdateTransactionAmountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateCustomFields</c> mutation.</summary>
	public Task<BraintreeResponse<UpdateCustomFieldsPayload>> UpdateCustomFieldsAsync(UpdateCustomFieldsInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdateCustomFieldsPayload>("updateCustomFields", TransactionsDocuments.UpdateCustomFields, TransactionsDocuments.UpdateCustomFieldsSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>voidTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<VoidTransactionPayload>> VoidTransactionAsync(VoidTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VoidTransactionPayload>("voidTransaction", TransactionsDocuments.VoidTransaction, TransactionsDocuments.VoidTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>reverseTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<ReverseTransactionPayload>> ReverseTransactionAsync(ReverseTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<ReverseTransactionPayload>("reverseTransaction", TransactionsDocuments.ReverseTransaction, TransactionsDocuments.ReverseTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>reverseEmvTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ReverseEmvTransactionAsync(ReverseEmvTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("reverseEmvTransaction", TransactionsDocuments.ReverseEmvTransaction, TransactionsDocuments.ReverseEmvTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>reverseRefund</c> mutation.</summary>
	public Task<BraintreeResponse<RefundTransactionPayload>> ReverseRefundAsync(ReverseRefundInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RefundTransactionPayload>("reverseRefund", TransactionsDocuments.ReverseRefund, TransactionsDocuments.ReverseRefundSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>refundTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<RefundTransactionPayload>> RefundTransactionAsync(RefundTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RefundTransactionPayload>("refundTransaction", TransactionsDocuments.RefundTransaction, TransactionsDocuments.RefundTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>refundCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<RefundCreditCardPayload>> RefundCreditCardAsync(RefundCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RefundCreditCardPayload>("refundCreditCard", TransactionsDocuments.RefundCreditCard, TransactionsDocuments.RefundCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>refundInStoreCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<RefundCreditCardPayload>> RefundInStoreCreditCardAsync(RefundInStoreCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RefundCreditCardPayload>("refundInStoreCreditCard", TransactionsDocuments.RefundInStoreCreditCard, TransactionsDocuments.RefundInStoreCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createOfflineDeclinedTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> CreateOfflineDeclinedTransactionAsync(CreateOfflineDeclinedTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("createOfflineDeclinedTransaction", TransactionsDocuments.CreateOfflineDeclinedTransaction, TransactionsDocuments.CreateOfflineDeclinedTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createTransactionPackageTracking</c> mutation.</summary>
	public Task<BraintreeResponse<CreateTransactionPackageTrackingPayload>> CreateTransactionPackageTrackingAsync(CreateTransactionPackageTrackingInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<CreateTransactionPackageTrackingPayload>("createTransactionPackageTracking", TransactionsDocuments.CreateTransactionPackageTracking, TransactionsDocuments.CreateTransactionPackageTrackingSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>sandboxSettleTransaction</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> SandboxSettleTransactionAsync(SandboxSettleTransactionInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("sandboxSettleTransaction", TransactionsDocuments.SandboxSettleTransaction, TransactionsDocuments.SandboxSettleTransactionSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>performThreeDSecureLookup</c> mutation.</summary>
	public Task<BraintreeResponse<PerformThreeDSecureLookupPayload>> PerformThreeDSecureLookupAsync(PerformThreeDSecureLookupInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PerformThreeDSecureLookupPayload>("performThreeDSecureLookup", TransactionsDocuments.PerformThreeDSecureLookup, TransactionsDocuments.PerformThreeDSecureLookupSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>createTransactionRiskContext</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionRiskContextPayload>> CreateTransactionRiskContextAsync(CreateTransactionRiskContextInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionRiskContextPayload>("createTransactionRiskContext", TransactionsDocuments.CreateTransactionRiskContext, TransactionsDocuments.CreateTransactionRiskContextSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>evaluateTransactionRisk</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionRiskEvaluatePayload>> EvaluateTransactionRiskAsync(EvaluateTransactionRiskInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionRiskEvaluatePayload>("evaluateTransactionRisk", TransactionsDocuments.EvaluateTransactionRisk, TransactionsDocuments.EvaluateTransactionRiskSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>submitTransactionFeedback</c> mutation.</summary>
	public Task<BraintreeResponse<SubmitFeedbackPayload>> SubmitTransactionFeedbackAsync(SubmitTransactionFeedbackInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<SubmitFeedbackPayload>("submitTransactionFeedback", TransactionsDocuments.SubmitTransactionFeedback, TransactionsDocuments.SubmitTransactionFeedbackSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>transactions</c> query.</summary>
	public Task<BraintreeResponse<TransactionConnection>> SearchAsync(TransactionSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionConnection>("transactions", TransactionsDocuments.Transactions, TransactionsDocuments.TransactionsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>refunds</c> query.</summary>
	public Task<BraintreeResponse<RefundConnection>> SearchRefundsAsync(RefundSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RefundConnection>("refunds", TransactionsDocuments.Refunds, TransactionsDocuments.RefundsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);

	/// <summary>The <c>payments</c> query.</summary>
	public Task<BraintreeResponse<PaymentConnection>> SearchPaymentsAsync(PaymentSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<PaymentConnection>("payments", TransactionsDocuments.Payments, TransactionsDocuments.PaymentsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);
}
