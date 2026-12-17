using Newtonsoft.Json.Linq;
using PaymentProviders.Api.Braintree.Models;

namespace PaymentProviders.Api.Braintree.UnitTests;

/// <summary>Calls every generated operation once and checks what reaches Braintree.</summary>
public class AllOperationsTests
{
	private static TestCaseData Case(string field, Func<BraintreeApiClient, Task> call) =>
		new TestCaseData(field, call).SetName(field);

	private static IEnumerable<TestCaseData> Operations() => new[]
	{
		Case("authorizePaymentMethod", client => client.Transactions.AuthorizePaymentMethodAsync(new AuthorizePaymentMethodInput())),
		Case("authorizeCreditCard", client => client.Transactions.AuthorizeCreditCardAsync(new AuthorizeCreditCardInput())),
		Case("authorizeInStoreCreditCard", client => client.Transactions.AuthorizeInStoreCreditCardAsync(new AuthorizeInStoreCreditCardInput())),
		Case("chargePaymentMethod", client => client.Transactions.ChargePaymentMethodAsync(new ChargePaymentMethodInput())),
		Case("chargeCreditCard", client => client.Transactions.ChargeCreditCardAsync(new ChargeCreditCardInput())),
		Case("chargeInStoreCreditCard", client => client.Transactions.ChargeInStoreCreditCardAsync(new ChargeInStoreCreditCardInput())),
		Case("captureTransaction", client => client.Transactions.CaptureTransactionAsync(new CaptureTransactionInput())),
		Case("partialCaptureTransaction", client => client.Transactions.PartialCaptureTransactionAsync(new PartialCaptureTransactionInput())),
		Case("updateEmvCaptureData", client => client.Transactions.UpdateEmvCaptureDataAsync(new UpdateEmvCaptureDataInput())),
		Case("updateTransactionAmount", client => client.Transactions.UpdateTransactionAmountAsync(new UpdateTransactionAmountInput())),
		Case("updateCustomFields", client => client.Transactions.UpdateCustomFieldsAsync(new UpdateCustomFieldsInput())),
		Case("voidTransaction", client => client.Transactions.VoidTransactionAsync(new VoidTransactionInput())),
		Case("reverseTransaction", client => client.Transactions.ReverseTransactionAsync(new ReverseTransactionInput())),
		Case("reverseEmvTransaction", client => client.Transactions.ReverseEmvTransactionAsync(new ReverseEmvTransactionInput())),
		Case("reverseRefund", client => client.Transactions.ReverseRefundAsync(new ReverseRefundInput())),
		Case("refundTransaction", client => client.Transactions.RefundTransactionAsync(new RefundTransactionInput())),
		Case("refundCreditCard", client => client.Transactions.RefundCreditCardAsync(new RefundCreditCardInput())),
		Case("refundInStoreCreditCard", client => client.Transactions.RefundInStoreCreditCardAsync(new RefundInStoreCreditCardInput())),
		Case("createOfflineDeclinedTransaction", client => client.Transactions.CreateOfflineDeclinedTransactionAsync(new CreateOfflineDeclinedTransactionInput())),
		Case("createTransactionPackageTracking", client => client.Transactions.CreateTransactionPackageTrackingAsync(new CreateTransactionPackageTrackingInput())),
		Case("sandboxSettleTransaction", client => client.Transactions.SandboxSettleTransactionAsync(new SandboxSettleTransactionInput())),
		Case("performThreeDSecureLookup", client => client.Transactions.PerformThreeDSecureLookupAsync(new PerformThreeDSecureLookupInput())),
		Case("createTransactionRiskContext", client => client.Transactions.CreateTransactionRiskContextAsync(new CreateTransactionRiskContextInput())),
		Case("evaluateTransactionRisk", client => client.Transactions.EvaluateTransactionRiskAsync(new EvaluateTransactionRiskInput())),
		Case("submitTransactionFeedback", client => client.Transactions.SubmitTransactionFeedbackAsync(new SubmitTransactionFeedbackInput())),
		Case("transactions", client => client.Transactions.SearchAsync(new TransactionSearchInput())),
		Case("refunds", client => client.Transactions.SearchRefundsAsync(new RefundSearchInput())),
		Case("payments", client => client.Transactions.SearchPaymentsAsync(new PaymentSearchInput())),
		Case("authorizePayPalAccount", client => client.PayPal.AuthorizePayPalAccountAsync(new AuthorizePayPalAccountInput())),
		Case("chargePayPalAccount", client => client.PayPal.ChargePayPalAccountAsync(new ChargePayPalAccountInput())),
		Case("tokenizePayPalOneTimePayment", client => client.PayPal.TokenizePayPalOneTimePaymentAsync(new TokenizePayPalOneTimePaymentInput())),
		Case("createPayPalOneTimePayment", client => client.PayPal.CreatePayPalOneTimePaymentAsync(new CreatePayPalOneTimePaymentInput())),
		Case("updatePayPalOneTimePayment", client => client.PayPal.UpdatePayPalOneTimePaymentAsync(new UpdatePayPalOneTimePaymentInput())),
		Case("tokenizePayPalBillingAgreement", client => client.PayPal.TokenizePayPalBillingAgreementAsync(new TokenizePayPalBillingAgreementInput())),
		Case("createPayPalBillingAgreement", client => client.PayPal.CreatePayPalBillingAgreementAsync(new CreatePayPalBillingAgreementInput())),
		Case("vaultPayPalBillingAgreement", client => client.PayPal.VaultPayPalBillingAgreementAsync(new VaultPayPalBillingAgreementInput())),
		Case("createBillingAgreementJwt", client => client.PayPal.CreateBillingAgreementJwtAsync(new CreateBillingAgreementJwtInput())),
		Case("generateEditFundingInstrumentUrl", client => client.PayPal.GenerateEditFundingInstrumentUrlAsync(new GenerateEditFundingInstrumentUrlInput())),
		Case("paypalBillingAgreementDetails", client => client.PayPal.GetBillingAgreementDetailsAsync(new PayPalBillingAgreementDetailsInput())),
		Case("paypalOrderDetails", client => client.PayPal.GetOrderDetailsAsync(new PayPalOrderDetailsInput())),
		Case("authorizeVenmoAccount", client => client.Venmo.AuthorizeVenmoAccountAsync(new AuthorizeVenmoAccountInput())),
		Case("chargeVenmoAccount", client => client.Venmo.ChargeVenmoAccountAsync(new ChargeVenmoAccountInput())),
		Case("createVenmoPaymentContext", client => client.Venmo.CreateVenmoPaymentContextAsync(new CreateVenmoPaymentContextInput())),
		Case("chargeUsBankAccount", client => client.UsBankAccounts.ChargeUsBankAccountAsync(new ChargeUsBankAccountInput())),
		Case("vaultUsBankAccount", client => client.UsBankAccounts.VaultUsBankAccountAsync(new VaultUsBankAccountInput())),
		Case("refundUsBankAccount", client => client.UsBankAccounts.RefundUsBankAccountAsync(new RefundUsBankAccountInput())),
		Case("verifyUsBankAccount", client => client.UsBankAccounts.VerifyUsBankAccountAsync(new VerifyUsBankAccountInput())),
		Case("confirmMicroTransferAmounts", client => client.UsBankAccounts.ConfirmMicroTransferAmountsAsync(new ConfirmMicroTransferAmountsInput())),
		Case("tokenizeUsBankAccount", client => client.UsBankAccounts.TokenizeUsBankAccountAsync(new TokenizeUsBankAccountInput())),
		Case("vaultPaymentMethod", client => client.PaymentMethods.VaultPaymentMethodAsync(new VaultPaymentMethodInput())),
		Case("vaultCreditCard", client => client.PaymentMethods.VaultCreditCardAsync(new VaultCreditCardInput())),
		Case("verifyPaymentMethod", client => client.PaymentMethods.VerifyPaymentMethodAsync(new VerifyPaymentMethodInput())),
		Case("verifyCreditCard", client => client.PaymentMethods.VerifyCreditCardAsync(new VerifyCreditCardInput())),
		Case("deletePaymentMethodFromVault", client => client.PaymentMethods.DeletePaymentMethodFromVaultAsync(new DeletePaymentMethodFromVaultInput())),
		Case("tokenizeCustomActionsPaymentMethod", client => client.PaymentMethods.TokenizeCustomActionsPaymentMethodAsync(new TokenizeCustomActionsPaymentMethodInput())),
		Case("tokenizeCreditCard", client => client.PaymentMethods.TokenizeCreditCardAsync(new TokenizeCreditCardInput())),
		Case("tokenizeMagstripeCard", client => client.PaymentMethods.TokenizeMagstripeCardAsync(new TokenizeMagstripeCardInput())),
		Case("tokenizeEmvCard", client => client.PaymentMethods.TokenizeEmvCardAsync(new TokenizeEmvCardInput())),
		Case("tokenizeCvv", client => client.PaymentMethods.TokenizeCvvAsync(new TokenizeCvvInput())),
		Case("tokenizeNetworkToken", client => client.PaymentMethods.TokenizeNetworkTokenAsync(new TokenizeNetworkTokenInput())),
		Case("updateCreditCardBillingAddress", client => client.PaymentMethods.UpdateCreditCardBillingAddressAsync(new UpdateCreditCardBillingAddressInput())),
		Case("updateCreditCardCardholderName", client => client.PaymentMethods.UpdateCreditCardCardholderNameAsync(new UpdateCreditCardCardholderNameInput())),
		Case("updateCreditCardExpirationDate", client => client.PaymentMethods.UpdateCreditCardExpirationDateAsync(new UpdateCreditCardExpirationDateInput())),
		Case("verifications", client => client.PaymentMethods.SearchVerificationsAsync(new VerificationSearchInput())),
		Case("registerApplePayDomains", client => client.ApplePay.RegisterApplePayDomainsAsync(new RegisterApplePayDomainsInput())),
		Case("unregisterApplePayDomain", client => client.ApplePay.UnregisterApplePayDomainAsync(new UnregisterApplePayDomainInput())),
		Case("applePayRegisteredDomains", client => client.ApplePay.ListRegisteredDomainsAsync()),
		Case("tokenizeApplePayCard", client => client.ApplePay.TokenizeApplePayCardAsync(new TokenizeApplePayCardInput())),
		Case("createApplePayWebSession", client => client.ApplePay.CreateApplePayWebSessionAsync(new CreateApplePayWebSessionInput())),
		Case("createLocalPaymentContext", client => client.LocalPayments.CreateLocalPaymentContextAsync(new CreateLocalPaymentContextInput())),
		Case("createNonInstantLocalPaymentContext", client => client.LocalPayments.CreateNonInstantLocalPaymentContextAsync(new CreateNonInstantLocalPaymentContextInput())),
		Case("createCustomer", client => client.Customers.CreateCustomerAsync(new CreateCustomerInput())),
		Case("updateCustomer", client => client.Customers.UpdateCustomerAsync(new UpdateCustomerInput())),
		Case("deleteCustomer", client => client.Customers.DeleteCustomerAsync(new DeleteCustomerInput())),
		Case("customers", client => client.Customers.SearchAsync(new CustomerSearchInput())),
		Case("createClientToken", client => client.ClientTokens.CreateClientTokenAsync(new CreateClientTokenInput())),
		Case("createUniversalAccessToken", client => client.ClientTokens.CreateUniversalAccessTokenAsync(new CreateUniversalAccessTokenInput())),
		Case("createOAuthClientSecret", client => client.OAuthClientSecrets.CreateOAuthClientSecretAsync(new CreateOAuthClientSecretInput())),
		Case("disableOAuthClientSecret", client => client.OAuthClientSecrets.DisableOAuthClientSecretAsync(new DisableOAuthClientSecretInput())),
		Case("deleteOAuthClientSecret", client => client.OAuthClientSecrets.DeleteOAuthClientSecretAsync(new DeleteOAuthClientSecretInput())),
		Case("acceptDispute", client => client.Disputes.AcceptDisputeAsync(new AcceptDisputeInput())),
		Case("finalizeDispute", client => client.Disputes.FinalizeDisputeAsync(new FinalizeDisputeInput())),
		Case("createDisputeTextEvidence", client => client.Disputes.CreateDisputeTextEvidenceAsync(new CreateDisputeTextEvidenceInput())),
		Case("deleteDisputeEvidence", client => client.Disputes.DeleteDisputeEvidenceAsync(new DeleteDisputeEvidenceInput())),
		Case("submitDisputeFeedback", client => client.Disputes.SubmitDisputeFeedbackAsync(new SubmitDisputeFeedbackInput())),
		Case("disputes", client => client.Disputes.SearchAsync(new DisputeSearchInput())),
		Case("createRecurringBillingSubscription", client => client.RecurringBilling.CreateRecurringBillingSubscriptionAsync(new CreateRecurringBillingSubscriptionInput())),
		Case("updateRecurringBillingSubscription", client => client.RecurringBilling.UpdateRecurringBillingSubscriptionAsync(new UpdateRecurringBillingSubscriptionInput())),
		Case("cancelRecurringBillingSubscription", client => client.RecurringBilling.CancelRecurringBillingSubscriptionAsync(new CancelRecurringBillingSubscriptionInput())),
		Case("chargeRecurringBillingSubscription", client => client.RecurringBilling.ChargeRecurringBillingSubscriptionAsync(new ChargeRecurringBillingSubscriptionInput())),
		Case("recurringBillingSubscriptions", client => client.RecurringBilling.SearchSubscriptionsAsync(new RecurringBillingSubscriptionSearchInput())),
		Case("createRecurringBillingSubscriptionPlan", client => client.RecurringBilling.CreateRecurringBillingSubscriptionPlanAsync(new CreateRecurringBillingSubscriptionPlanInput())),
		Case("updateRecurringBillingSubscriptionPlan", client => client.RecurringBilling.UpdateRecurringBillingSubscriptionPlanAsync(new UpdateRecurringBillingSubscriptionPlanInput())),
		Case("deleteRecurringBillingSubscriptionPlan", client => client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanAsync(new DeleteRecurringBillingSubscriptionPlanInput())),
		Case("recurringBillingSubscriptionPlans", client => client.RecurringBilling.ListPlansAsync()),
		Case("createRecurringBillingSubscriptionPlanAddOnTemplate", client => client.RecurringBilling.CreateRecurringBillingSubscriptionPlanAddOnTemplateAsync(new CreateRecurringBillingSubscriptionPlanAddOnTemplateInput())),
		Case("updateRecurringBillingSubscriptionPlanAddOnTemplate", client => client.RecurringBilling.UpdateRecurringBillingSubscriptionPlanAddOnTemplateAsync(new UpdateRecurringBillingSubscriptionPlanAddOnTemplateInput())),
		Case("deleteRecurringBillingSubscriptionPlanAddOnTemplate", client => client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanAddOnTemplateAsync(new DeleteRecurringBillingSubscriptionPlanAddOnTemplateInput())),
		Case("recurringBillingSubscriptionPlanAddOns", client => client.RecurringBilling.ListPlanAddOnsAsync()),
		Case("createRecurringBillingSubscriptionPlanDiscountTemplate", client => client.RecurringBilling.CreateRecurringBillingSubscriptionPlanDiscountTemplateAsync(new CreateRecurringBillingSubscriptionPlanDiscountTemplateInput())),
		Case("updateRecurringBillingSubscriptionPlanDiscountTemplate", client => client.RecurringBilling.UpdateRecurringBillingSubscriptionPlanDiscountTemplateAsync(new UpdateRecurringBillingSubscriptionPlanDiscountTemplateInput())),
		Case("deleteRecurringBillingSubscriptionPlanDiscountTemplate", client => client.RecurringBilling.DeleteRecurringBillingSubscriptionPlanDiscountTemplateAsync(new DeleteRecurringBillingSubscriptionPlanDiscountTemplateInput())),
		Case("recurringBillingSubscriptionPlanDiscounts", client => client.RecurringBilling.ListPlanDiscountsAsync()),
		Case("pingInStoreReader", client => client.InStore.PingReaderAsync("id")),
		Case("inStoreReaders", client => client.InStore.SearchReadersAsync(new InStoreReaderSearchInput())),
		Case("inStoreLocations", client => client.InStore.ListLocationsAsync()),
		Case("searchInStoreLocations", client => client.InStore.SearchLocationsAsync(new InStoreLocationSearchInput())),
		Case("createInStoreLocation", client => client.InStore.CreateInStoreLocationAsync(new CreateInStoreLocationInput())),
		Case("updateInStoreLocation", client => client.InStore.UpdateInStoreLocationAsync(new UpdateInStoreLocationInput())),
		Case("deleteInStoreLocation", client => client.InStore.DeleteInStoreLocationAsync(new DeleteInStoreLocationInput())),
		Case("pairInStoreReader", client => client.InStore.PairInStoreReaderAsync(new PairInStoreReaderInput())),
		Case("updateInStoreReader", client => client.InStore.UpdateInStoreReaderAsync(new UpdateInStoreReaderInput())),
		Case("requestChargeFromInStoreReader", client => client.InStore.RequestChargeFromInStoreReaderAsync(new RequestChargeFromInStoreReaderInput())),
		Case("requestAuthorizeFromInStoreReader", client => client.InStore.RequestAuthorizeFromInStoreReaderAsync(new RequestAuthorizeFromInStoreReaderInput())),
		Case("requestCancelFromInStoreReader", client => client.InStore.RequestCancelFromInStoreReaderAsync(new RequestCancelFromInStoreReaderInput())),
		Case("requestRefundFromInStoreReader", client => client.InStore.RequestRefundFromInStoreReaderAsync(new RequestRefundFromInStoreReaderInput())),
		Case("requestVaultFromInStoreReader", client => client.InStore.RequestVaultFromInStoreReaderAsync(new RequestVaultFromInStoreReaderInput())),
		Case("requestTextDisplayFromInStoreReader", client => client.InStore.RequestTextDisplayFromInStoreReaderAsync(new RequestTextDisplayFromInStoreReaderInput())),
		Case("requestItemDisplayFromInStoreReader", client => client.InStore.RequestItemDisplayFromInStoreReaderAsync(new RequestItemDisplayFromInStoreReaderInput())),
		Case("requestFirmwareUpdateFromInStoreReader", client => client.InStore.RequestFirmwareUpdateFromInStoreReaderAsync(new RequestFirmwareUpdateFromInStoreReaderInput())),
		Case("requestSignaturePromptFromInStoreReader", client => client.InStore.RequestSignaturePromptFromInStoreReaderAsync(new RequestSignaturePromptFromInStoreReaderInput())),
		Case("requestConfirmationPromptFromInStoreReader", client => client.InStore.RequestConfirmationPromptFromInStoreReaderAsync(new RequestConfirmationPromptFromInStoreReaderInput())),
		Case("requestNonPciCardDataFromInStoreReader", client => client.InStore.RequestNonPciCardDataFromInStoreReaderAsync(new RequestNonPciCardDataFromInStoreReaderInput())),
		Case("requestAmountPromptFromInStoreReader", client => client.InStore.RequestAmountPromptFromInStoreReaderAsync(new RequestAmountPromptFromInStoreReaderInput())),
		Case("requestMultiChoiceSingleSelectPromptFromInStoreReader", client => client.InStore.RequestMultiChoiceSingleSelectPromptFromInStoreReaderAsync(new RequestMultiChoiceSingleSelectPromptFromInStoreReaderInput())),
		Case("requestTextPromptFromInStoreReader", client => client.InStore.RequestTextPromptFromInStoreReaderAsync(new RequestTextPromptFromInStoreReaderInput())),
		Case("requestPrintFromInStoreReader", client => client.InStore.RequestPrintFromInStoreReaderAsync(new RequestPrintFromInStoreReaderInput())),
		Case("ping", client => client.Account.PingAsync()),
		Case("viewer", client => client.Account.GetViewerAsync()),
		Case("clientConfiguration", client => client.Account.GetClientConfigurationAsync()),
		Case("idsFromLegacyIds", client => client.Account.GetIdsFromLegacyIdsAsync(new IdsFromLegacyIdsInput())),
		Case("roles", client => client.Account.SearchRolesAsync(new RoleSearchInput())),
		Case("businessAccountCreationRequests", client => client.Account.SearchBusinessAccountCreationRequestsAsync(new BusinessAccountCreationRequestSearchInput())),
		Case("generateExchangeRateQuote", client => client.ExchangeRates.GenerateExchangeRateQuoteAsync(new GenerateExchangeRateQuoteInput()))
	};

	[TestCaseSource(nameof(Operations))]
	public async Task SendsTheOperation(string field, Func<BraintreeApiClient, Task> call)
	{
		var stub = new StubHandler();

		await call(TestClient.Create(stub));

		var request = stub.Requests.Single();
		var body = JObject.Parse(stub.Bodies.Single());
		var document = (string)body["query"]!;
		Assert.Multiple(() =>
		{
			Assert.That(request.Method, Is.EqualTo(HttpMethod.Post));
			Assert.That(document, Does.Match(@"^(query|mutation) \w+"));
			Assert.That(document, Does.Match(@"\{ " + field + @"\b"));
			Assert.That(document.Count(c => c == '{'), Is.EqualTo(document.Count(c => c == '}')));
		});
	}
}
