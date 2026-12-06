namespace PaymentProviders.Api.Braintree.Documents;

internal static class VenmoDocuments
{
	public const string AuthorizeVenmoAccount = "mutation AuthorizeVenmoAccount($input: AuthorizeVenmoAccountInput!) { authorizeVenmoAccount(input: $input)";

	public const string AuthorizeVenmoAccountSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
  paymentMethodSnapshot {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  billingAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string ChargeVenmoAccount = "mutation ChargeVenmoAccount($input: ChargeVenmoAccountInput!) { chargeVenmoAccount(input: $input)";

	public const string ChargeVenmoAccountSelection =
		@"clientMutationId
transaction {
  id
  legacyId
  createdAt
  paymentMethodSnapshot {
    __typename
    ... on CustomActionsPaymentMethodDetails {
      actionName
    }
    ... on CreditCardDetails {
      brandCode
      last4
      bin
      expirationMonth
      expirationYear
      cardholderName
      uniqueNumberIdentifier
      cardOnFileNetworkTokenized
      paymentAccountReference
    }
    ... on PayPalTransactionDetails {
      authorizationId
      captureId
      customField
      payerStatus
      paymentId
      sellerProtectionStatus
      taxId
      taxIdType
      description
      appUsedForScanning
      recipientEmail
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType_as_UsBankAccountDetails: accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on LocalPaymentDetails {
      type
      displayName
      implicitlyVaultedPaymentMethodId
    }
    ... on CreditCardTransactionDetails {
      networkTransactionId
      accountType_as_CreditCardTransactionDetails: accountType
      acquirerReferenceNumber
      processedWithCardOnFileNetworkToken
    }
    ... on SEPADirectDebitTransactionDetails {
      captureId
      paymentId
    }
    ... on UsBankAccountTransactionDetails {
      achType
      requestedAchType
    }
  }
  paymentMethod {
    id
    legacyId
    usage
    createdAt
  }
  amount {
    value
    currencyCode
  }
  initialRequestedAuthorizationAmount {
    value
    currencyCode
  }
  customFields {
    name
    value
  }
  merchantId
  merchantAccountId
  merchantName
  merchantAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  orderId
  purchaseOrderNumber
  status
  processorAuthorizationResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    authorizationId
    additionalInformation
    retrievalReferenceNumber
    emvData
    mastercardTransactionLinkId
  }
  processorSettlementResponse {
    legacyCode
    message
    achReturnCode
    achRejectReason
  }
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  descriptor {
    name
    phone
    url
  }
  statusHistory {
    __typename
    ... on AuthorizationExpiredEvent {
      status
      timestamp
      source
      terminal
    }
    ... on AuthorizedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      authorizationExpiresAt
      userName
    }
    ... on FailedEvent {
      status
      timestamp
      source
      riskDecision
      terminal
      userName
    }
    ... on GatewayRejectedEvent {
      status
      timestamp
      source
      gatewayRejectionReason
      riskDecision
      terminal
      userName
    }
    ... on ProcessorDeclinedEvent {
      status
      timestamp
      source
      declineType
      riskDecision
      terminal
      userName
    }
    ... on SettledEvent {
      status
      timestamp
      source
      terminal
      settlementBatchId
    }
    ... on SettlementConfirmedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementDeclinedEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SettlementPendingEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on SettlingEvent {
      status
      timestamp
      source
      terminal
    }
    ... on SubmittedForSettlementEvent {
      status
      timestamp
      source
      terminal
      userName
    }
    ... on VoidedEvent {
      status
      timestamp
      source
      terminal
      userName
    }
  }
  channel
  source
  customer {
    id
    legacyId
    company
    createdAt
    email
    firstName
    lastName
    phoneNumber
    fax
    website
  }
  shipping {
    shippingAmount
    shipsFromPostalCode
    shippingMethod
    shippingTaxAmount
  }
  tax {
    taxAmount
    taxExempt
  }
  scaExemptionRequested
  discountAmount
  surchargeAmount
  lineItems {
    name
    kind
    quantity
    unitAmount
    totalAmount
    unitTaxAmount
    taxAmount
    discountAmount
    unitOfMeasure
    productCode
    commodityCode
    description
    url
    itemType
    imageUrl
  }
  refunds {
    id
    legacyId
    createdAt
    orderId
    status
    merchantAccountId
    source
    surchargeAmount
    paymentInitiatedAt
    merchantId
  }
  partialCaptureDetails {
    __typename
  }
  disputes {
    id
    legacyId
    caseNumber
    createdAt
    receivedDate
    referenceNumber
    responseDeadline
    replyByDate
    type
    status
    protectionLevel
    preDisputeProgram
    remainingFileEvidenceStorage
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  billingAddress {
    company
    addressLine1
    addressLine2
    fullName
    adminArea2
    adminArea1
    postalCode
    countryCode
  }
  authorizationAdjustments {
    successful
    timestamp
  }
  retried
  upcomingRetryDate
  installmentDetails {
    count
  }
  paymentInitiatedAt
  processingMode
  partiallyAuthorized
}";

	public const string CreateVenmoPaymentContext = "mutation CreateVenmoPaymentContext($input: CreateVenmoPaymentContextInput!) { createVenmoPaymentContext(input: $input)";

	public const string CreateVenmoPaymentContextSelection =
		@"clientMutationId
venmoPaymentContext {
  id
  merchantId
  intent
  createdAt
  updatedAt
  status
  environment
  isFinalAmount
  expiresAt
  paymentMethodId
  clientSDKMetadata {
    platform
    sessionId
    version
    integration
  }
  paymentMethodUsage
  customerClient
  merchantProfileId
  parentPaymentContextId
  displayName
  payerInfo {
    firstName
    lastName
    phoneNumber
    email
    externalId
    userName
  }
  paysheetDetails {
    collectCustomerBillingAddress
    collectCustomerShippingAddress
  }
  returnUrl
  venmoRiskCorrelationId
}";
}
