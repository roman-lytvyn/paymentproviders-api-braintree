namespace PaymentProviders.Api.Braintree.Documents;

internal static class LocalPaymentsDocuments
{
	public const string CreateLocalPaymentContext = "mutation CreateLocalPaymentContext($input: CreateLocalPaymentContextInput!) { createLocalPaymentContext(input: $input)";

	public const string CreateLocalPaymentContextSelection =
		@"clientMutationId
paymentContext {
  id
  legacyId
  type
  approvalUrl
  amount {
    value
    currencyCode
  }
  merchantAccountId
  transactedAt
  approvedAt
  createdAt
  updatedAt
  expiredAt
  paymentId
  orderId
}";

	public const string CreateNonInstantLocalPaymentContext = "mutation CreateNonInstantLocalPaymentContext($input: CreateNonInstantLocalPaymentContextInput!) { createNonInstantLocalPaymentContext(input: $input)";

	public const string CreateNonInstantLocalPaymentContextSelection =
		@"clientMutationId
paymentContext {
  id
  legacyId
  type
  approvalUrl
  amount {
    value
    currencyCode
  }
  merchantAccountId
  transactedAt
  approvedAt
  createdAt
  updatedAt
  expiredAt
  paymentId
  orderId
}";
}
