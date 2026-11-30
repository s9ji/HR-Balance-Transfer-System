namespace TransferBalanceHR.Models;

public enum TransferMode
{
    /// <summary>
    /// إنشاء قاعدة بيانات جديدة للسنة المالية الجديدة ونقل البنية والأدلة والأرصدة إليها.
    /// </summary>
    NewDatabase = 0,

    /// <summary>
    /// النقل إلى قاعدة بيانات موجودة مسبقاً.
    /// </summary>
    ExistingDatabase = 1,

    /// <summary>
    /// النقل السريع عبر النسخ الاحتياطي والاستعادة ثم تفريغ الحركات (يتطلب نفس السيرفر وإصدار هدف مساوي أو أحدث).
    /// </summary>
    FastBackupRestore = 2
}

public sealed class TransferOptions
{
    public TransferMode Mode { get; set; } = TransferMode.NewDatabase;
    public DateTime CycleStartDate { get; set; } = new DateTime(DateTime.Now.Year + 1, 1, 1);

    /// <summary>
    /// تاريخ إقفال الفترة السابقة (يوم قبل بداية السنة الجديدة).
    /// </summary>
    public DateTime CopyBalanceDate => CycleStartDate.Date.AddDays(-1);

    public bool IsTrialRun { get; set; } = true;
    public bool LockAccounts { get; set; }
    public string? CloseAccountName { get; set; }

    public bool TransferAccountsInExistingMode { get; set; } = true;
    public bool TransferHRVacations { get; set; } = true;
    public bool TransferAssets { get; set; }
    public bool IndexDataOnly { get; set; }
    public bool LockSourceDatabaseReadOnly { get; set; }

    public bool CreateBackupBeforeTransfer { get; set; }
    public string BackupFolderPath { get; set; } = string.Empty;
    public string NewDatabaseDataFolderPath { get; set; } = string.Empty;

    /// <summary>
    /// قائمة الجداول الأساسية الإضافية (مثل IndexTables في App.config).
    /// </summary>
    public string ExtraIndexTablesCsv { get; set; } = DefaultIndexTablesCsv;

    public const string DefaultIndexTablesCsv =
        "tblAccounts,tblAccountsDelegation,tblAccountsSlating,tblPOS_UpdateSellPrices,tblAgents,tblAgentsPCs," +
        "tblAgentsProposals,tblAgentsTargets,tblAgentsTargetsPermissions,tblAgentsUsers,tblBankAccounts,tblBanks," +
        "tblBlackList,tblBranches,tblBranchesTargets,tblChequesBooks,tblCostCenters,tblCountries,tblCurrencies," +
        "tblCurrenciesPrices,tblDeleteItemsLog,tblDocuments,tblDocumentsFunds,tblEncryptionEquation," +
        "tblInv_Users_Categories,tblExtraSettings,tblFavorite,tblGroups,tblGroupsItems,tblGroupsOfSystem," +
        "tblGroupSources,tblInv_BalancesInfo,tblInv_Barcodes,tblInv_Categories,tblInv_Colors," +
        "tblInv_CustomersItems,tblInv_CustomersSuppliers,tblInv_DistributorsInfo,tblInv_DocumentsStores," +
        "tblInv_InventorySetting,tblInv_Items,tblInv_ItemsBranches,tblInv_ItemsGroups,tblInv_ItemsUnits," +
        "tblInv_Brands,tblInv_Receivers,tblInv_ServiceItemsAccounts,tblInv_Delegatesbuy," +
        "tblInv_StoreDocumentTypes,tblInv_Stores,tblInv_SuppliersInfo,tblInv_Units,tblListSources," +
        "tbllng_Dictionary,tbllng_tblLanguage,tbllng_tblQuerySettings,tblMessages,tblMessageBranch," +
        "tblMyCode,tblNetPointsAccounts,tblOperations,tblOutgoingTransfersCurrenciesPrices,tblPCs," +
        "tblPermissions,tblPermissionsLocal,tblPersonalInformation,tblPOS_CustomersCard,tblPOS_ItemsBarcodes," +
        "tblPOS_ItemsWeight,tblPOS_PayMethods,tblPOS_Periods,tblPOS_PrintItemBarcod,tblPOS_RentersInfo," +
        "tblPOS_BalancesInfo,tblPOS_RentersItems,tblPOS_SalesPoints,tblPos_UpdateSellPrice," +
        "tblPOS_SalesPointUsers,tblPOS_SubScribersCard,tblPrivateKey,tblProtectedGroups,tblPublicKeys," +
        "tblPublicNumber,tblRegions,tblReplacedExpressions,tblSecondaryAccounts,tblSettings," +
        "tblSettingsLevels,tblSimpleEmployees,tblSpecialChequesBooks,tblStopAccounts,tblSystems," +
        "tblSystemUpdates,tblTargets,tblThePrice,tblPOS_BlackListBarcodes,tblTransfersDebitingMethods," +
        "tblTranslationDictionary,tblUsers,tblUsersBranches,tblUsersGroups,tblzSetNewBarcode,ThePrice," +
        "TTtblSearchTemplates,TTtblSearchTemplatesReport,tblInv_LSBuyItemsPrice,tblInv_LSBuyType," +
        "tblInv_LSInvoiceType,tblInv_LSDiscountMethods,tblInv_LSDiscountPercentageTypes," +
        "tblInv_LSItemsTypes,tblInv_LSMeritType,tblInv_LSMethodInventory,tblInv_LSMoveType," +
        "tblInv_LSOperationType,tblInv_LSOrderItemPrice,tblInv_LSSellItemsPrice,tblInv_LSStoreReceiving," +
        "tblInv_LSStoreReceivingType,tblInv_LSStoreSpendingType,tblInv_LSTheMethods,tblPOS_LSOPerationCard," +
        "tblInv_LSTypeCustomer,tblInv_LSTypeInventory,tblPOS_LSCardState,tblPOS_LSOfferStates," +
        "tblPos_LSSalesReturnInvoicePayStates,tblLSAccountStates,tblLSAmountStates,tblLSCashCheque," +
        "tblLSCashChequeAccount,tblLSCommissionStates,tblLSCSDocumentType,tblLSCurrencyStates," +
        "tblLSDebitingIncomingCheque,tblLSDebitingMethods,tblLSDebitingOutgoingCheque,tblLSDebitTime," +
        "tblLSDenyActions,tblLSDeservingCheque,tblLSGroupTypes,tblLSMessagesCategory,tblLSPermissions," +
        "tblLSPersonalType,tblLSProcuringCheque,tblLSRequestStates,tblLSSettingLevels," +
        "tblLSSimpleEmployeeState,tblLSTargetStates,tblLSTargetTypes,tblInv_LinkCategoriesWithCostsCenters," +
        "tblInv_StopItems,tblInv_LSBranchItemsPrice,tblInv_BuyOrderModel,tblInv_BuyOrderModelDetails," +
        "tblInv_ItemsConvertingModel,tblInv_ItemsConvertingModelDetails,tblInv_ManufactringModel," +
        "tblInv_ManufactringModelDetails";
}
