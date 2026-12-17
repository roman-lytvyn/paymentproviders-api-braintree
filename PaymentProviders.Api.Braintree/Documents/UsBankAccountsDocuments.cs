namespace PaymentProviders.Api.Braintree.Documents;

internal static class UsBankAccountsDocuments
{
	public const string ChargeUsBankAccount = "mutation ChargeUsBankAccount($input: ChargeUsBankAccountInput!) { chargeUsBankAccount(input: $input)";

	public const string ChargeUsBankAccountSelection =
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

	public const string VaultUsBankAccount = "mutation VaultUsBankAccount($input: VaultUsBankAccountInput!) { vaultUsBankAccount(input: $input)";

	public const string VaultUsBankAccountSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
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
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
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
}
verification {
  id
  legacyId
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
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string RefundUsBankAccount = "mutation RefundUsBankAccount($input: RefundUsBankAccountInput!) { refundUsBankAccount(input: $input)";

	public const string RefundUsBankAccountSelection =
		@"clientMutationId
refund {
  id
  legacyId
  createdAt
  amount {
    value
    currencyCode
  }
  orderId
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
  details {
    __typename
    ... on PayPalRefundDetails {
      refundId_as_PayPalRefundDetails: refundId
      description
      reason
    }
    ... on PayPalLocalPaymentRefundDetails {
      refundId_as_PayPalLocalPaymentRefundDetails: refundId
    }
    ... on SEPADirectDebitRefundDetails {
      refundId_as_SEPADirectDebitRefundDetails: refundId
      paymentId
    }
  }
  merchantAccountId
  source
  refundedTransaction {
    id
    legacyId
    createdAt
    merchantId
    merchantAccountId
    merchantName
    orderId
    purchaseOrderNumber
    status
    channel
    source
    scaExemptionRequested
    discountAmount
    surchargeAmount
    retried
    upcomingRetryDate
    paymentInitiatedAt
    processingMode
    partiallyAuthorized
  }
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
  customFields {
    name
    value
  }
  descriptor {
    name
    phone
    url
  }
  disbursementDetails {
    date
    exchangeRate
    fundsHeld
  }
  paymentInitiatedAt
  merchantId
}";

	public const string VerifyUsBankAccount = "mutation VerifyUsBankAccount($input: VerifyUsBankAccountInput!) { verifyUsBankAccount(input: $input)";

	public const string VerifyUsBankAccountSelection =
		@"clientMutationId
verification {
  id
  legacyId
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
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}";

	public const string ConfirmMicroTransferAmounts = "mutation ConfirmMicroTransferAmounts($input: ConfirmMicroTransferAmountsInput!) { confirmMicroTransferAmounts(input: $input)";

	public const string ConfirmMicroTransferAmountsSelection =
		@"clientMutationId
verification {
  id
  legacyId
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
  merchantAccountId
  status
  processorResponse {
    legacyCode
    message
    cvvResponse
    avsPostalCodeResponse
    avsStreetAddressResponse
    additionalInformation
    mastercardTransactionLinkId
  }
  networkResponse {
    code
    message
  }
  createdAt
  gatewayRejectionReason
  riskData {
    id
    decision
    decisionReasons
    deviceDataCaptured
    fraudServiceProvider
    score
  }
  paymentMethodVerificationDetails {
    __typename
    ... on UsBankAccountVerificationDetails {
      method
      verificationDeterminedAt
    }
  }
}
status";

	public const string TokenizeUsBankAccount = "mutation TokenizeUsBankAccount($input: TokenizeUsBankAccountInput!) { tokenizeUsBankAccount(input: $input)";

	public const string TokenizeUsBankAccountSelection =
		@"clientMutationId
paymentMethod {
  id
  legacyId
  usage
  createdAt
  details {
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
    ... on PayPalAccountDetails {
      billingAgreementId
      email
      phone
      payerId
      firstName
      lastName
      cobrandedCardLabel
      limitedUseOrderId
      fundingSourceDescription
      vaultedBillingAgreementId
    }
    ... on SamsungPayCardDetails {
      brand
      brandCode
      bin
      sourceCardLast4
    }
    ... on VenmoAccountDetails {
      username
      venmoUserId
    }
    ... on UsBankAccountDetails {
      accountholderName
      accountType
      ownershipType
      bankName
      last4
      routingNumber
      verified
    }
    ... on SEPADirectDebitAccountDetails {
      merchantOrPartnerCustomerId
      last4
      bankReferenceToken
      mandateType
    }
  }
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
}";
}
