using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>US bank account operations.</summary>
public partial class UsBankAccountsService
{
	private readonly BraintreeTransport _transport;

	internal UsBankAccountsService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>chargeUsBankAccount</c> mutation.</summary>
	public Task<BraintreeResponse<TransactionPayload>> ChargeUsBankAccountAsync(ChargeUsBankAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TransactionPayload>("chargeUsBankAccount", UsBankAccountsDocuments.ChargeUsBankAccount, UsBankAccountsDocuments.ChargeUsBankAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>vaultUsBankAccount</c> mutation.</summary>
	public Task<BraintreeResponse<VaultPaymentMethodPayload>> VaultUsBankAccountAsync(VaultUsBankAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VaultPaymentMethodPayload>("vaultUsBankAccount", UsBankAccountsDocuments.VaultUsBankAccount, UsBankAccountsDocuments.VaultUsBankAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>refundUsBankAccount</c> mutation.</summary>
	public Task<BraintreeResponse<RefundUsBankAccountPayload>> RefundUsBankAccountAsync(RefundUsBankAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<RefundUsBankAccountPayload>("refundUsBankAccount", UsBankAccountsDocuments.RefundUsBankAccount, UsBankAccountsDocuments.RefundUsBankAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>verifyUsBankAccount</c> mutation.</summary>
	public Task<BraintreeResponse<VerifyPaymentMethodPayload>> VerifyUsBankAccountAsync(VerifyUsBankAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VerifyPaymentMethodPayload>("verifyUsBankAccount", UsBankAccountsDocuments.VerifyUsBankAccount, UsBankAccountsDocuments.VerifyUsBankAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>confirmMicroTransferAmounts</c> mutation.</summary>
	public Task<BraintreeResponse<ConfirmMicroTransferAmountsPayload>> ConfirmMicroTransferAmountsAsync(ConfirmMicroTransferAmountsInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<ConfirmMicroTransferAmountsPayload>("confirmMicroTransferAmounts", UsBankAccountsDocuments.ConfirmMicroTransferAmounts, UsBankAccountsDocuments.ConfirmMicroTransferAmountsSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeUsBankAccount</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeUsBankAccountPayload>> TokenizeUsBankAccountAsync(TokenizeUsBankAccountInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeUsBankAccountPayload>("tokenizeUsBankAccount", UsBankAccountsDocuments.TokenizeUsBankAccount, UsBankAccountsDocuments.TokenizeUsBankAccountSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);
}
