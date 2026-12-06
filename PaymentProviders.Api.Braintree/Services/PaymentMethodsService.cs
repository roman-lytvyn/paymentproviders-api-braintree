using PaymentProviders.Api.Braintree.Documents;
using PaymentProviders.Api.Braintree.Models;
using PaymentProviders.Api.Braintree.Transport;

namespace PaymentProviders.Api.Braintree.Services;

/// <summary>Payment method operations.</summary>
public partial class PaymentMethodsService
{
	private readonly BraintreeTransport _transport;

	internal PaymentMethodsService(BraintreeTransport transport) => _transport = transport;

	/// <summary>The <c>vaultPaymentMethod</c> mutation.</summary>
	public Task<BraintreeResponse<VaultPaymentMethodPayload>> VaultPaymentMethodAsync(VaultPaymentMethodInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VaultPaymentMethodPayload>("vaultPaymentMethod", PaymentMethodsDocuments.VaultPaymentMethod, PaymentMethodsDocuments.VaultPaymentMethodSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>vaultCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<VaultPaymentMethodPayload>> VaultCreditCardAsync(VaultCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VaultPaymentMethodPayload>("vaultCreditCard", PaymentMethodsDocuments.VaultCreditCard, PaymentMethodsDocuments.VaultCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>verifyPaymentMethod</c> mutation.</summary>
	public Task<BraintreeResponse<VerifyPaymentMethodPayload>> VerifyPaymentMethodAsync(VerifyPaymentMethodInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VerifyPaymentMethodPayload>("verifyPaymentMethod", PaymentMethodsDocuments.VerifyPaymentMethod, PaymentMethodsDocuments.VerifyPaymentMethodSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>verifyCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<VerifyPaymentMethodPayload>> VerifyCreditCardAsync(VerifyCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VerifyPaymentMethodPayload>("verifyCreditCard", PaymentMethodsDocuments.VerifyCreditCard, PaymentMethodsDocuments.VerifyCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>deletePaymentMethodFromVault</c> mutation.</summary>
	public Task<BraintreeResponse<DeletePaymentMethodFromVaultPayload>> DeletePaymentMethodFromVaultAsync(DeletePaymentMethodFromVaultInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<DeletePaymentMethodFromVaultPayload>("deletePaymentMethodFromVault", PaymentMethodsDocuments.DeletePaymentMethodFromVault, PaymentMethodsDocuments.DeletePaymentMethodFromVaultSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeCustomActionsPaymentMethod</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeCustomActionsPaymentMethodPayload>> TokenizeCustomActionsPaymentMethodAsync(TokenizeCustomActionsPaymentMethodInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeCustomActionsPaymentMethodPayload>("tokenizeCustomActionsPaymentMethod", PaymentMethodsDocuments.TokenizeCustomActionsPaymentMethod, PaymentMethodsDocuments.TokenizeCustomActionsPaymentMethodSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeCreditCard</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeCreditCardPayload>> TokenizeCreditCardAsync(TokenizeCreditCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeCreditCardPayload>("tokenizeCreditCard", PaymentMethodsDocuments.TokenizeCreditCard, PaymentMethodsDocuments.TokenizeCreditCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeMagstripeCard</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeMagstripeCardPayload>> TokenizeMagstripeCardAsync(TokenizeMagstripeCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeMagstripeCardPayload>("tokenizeMagstripeCard", PaymentMethodsDocuments.TokenizeMagstripeCard, PaymentMethodsDocuments.TokenizeMagstripeCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeEmvCard</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeEmvCardPayload>> TokenizeEmvCardAsync(TokenizeEmvCardInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeEmvCardPayload>("tokenizeEmvCard", PaymentMethodsDocuments.TokenizeEmvCard, PaymentMethodsDocuments.TokenizeEmvCardSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeCvv</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeCvvPayload>> TokenizeCvvAsync(TokenizeCvvInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeCvvPayload>("tokenizeCvv", PaymentMethodsDocuments.TokenizeCvv, PaymentMethodsDocuments.TokenizeCvvSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>tokenizeNetworkToken</c> mutation.</summary>
	public Task<BraintreeResponse<TokenizeNetworkTokenPayload>> TokenizeNetworkTokenAsync(TokenizeNetworkTokenInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<TokenizeNetworkTokenPayload>("tokenizeNetworkToken", PaymentMethodsDocuments.TokenizeNetworkToken, PaymentMethodsDocuments.TokenizeNetworkTokenSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateCreditCardBillingAddress</c> mutation.</summary>
	public Task<BraintreeResponse<UpdateCreditCardBillingAddressPayload>> UpdateCreditCardBillingAddressAsync(UpdateCreditCardBillingAddressInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdateCreditCardBillingAddressPayload>("updateCreditCardBillingAddress", PaymentMethodsDocuments.UpdateCreditCardBillingAddress, PaymentMethodsDocuments.UpdateCreditCardBillingAddressSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateCreditCardCardholderName</c> mutation.</summary>
	public Task<BraintreeResponse<UpdateCreditCardCardholderNamePayload>> UpdateCreditCardCardholderNameAsync(UpdateCreditCardCardholderNameInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdateCreditCardCardholderNamePayload>("updateCreditCardCardholderName", PaymentMethodsDocuments.UpdateCreditCardCardholderName, PaymentMethodsDocuments.UpdateCreditCardCardholderNameSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>updateCreditCardExpirationDate</c> mutation.</summary>
	public Task<BraintreeResponse<UpdateCreditCardExpirationDatePayload>> UpdateCreditCardExpirationDateAsync(UpdateCreditCardExpirationDateInput input, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<UpdateCreditCardExpirationDatePayload>("updateCreditCardExpirationDate", PaymentMethodsDocuments.UpdateCreditCardExpirationDate, PaymentMethodsDocuments.UpdateCreditCardExpirationDateSelection, new Dictionary<string, object?> { ["input"] = input }, requestOptions, cancellationToken);

	/// <summary>The <c>verifications</c> query.</summary>
	public Task<BraintreeResponse<VerificationConnection>> SearchVerificationsAsync(VerificationSearchInput input, long? first = null, string? after = null, BraintreeRequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
		_transport.ExecuteAsync<VerificationConnection>("verifications", PaymentMethodsDocuments.Verifications, PaymentMethodsDocuments.VerificationsSelection, new Dictionary<string, object?> { ["input"] = input, ["first"] = first, ["after"] = after }, requestOptions, cancellationToken);
}
