using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Net;
using System.Text;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using NiceApplications.AASearchController.Common;
using NiceApplications.BaseQuery.Client.Common;
using NiceApplications.BaseQuery.Client.Common.GUIComponents;
using NiceApplications.BaseQueryClient;
using NiceApplications.BaseQueryClient.GUIComponents;
using NiceApplications.CoachingTool.Common;
using NiceApplications.CommunicationLayer;
using NiceApplications.DevExpressControls;
using NiceApplications.DevExpressControls.CustomRepositories;
using NiceApplications.EvaluationForms.Common;
using NiceApplications.NBAClient.InteractionQuery.GUIComponents;
using NiceApplications.NifViewerControls;
using NiceApplications.Playback.Common;
using NiceApplications.RequestClient.Shared.Wizard;
using NiceApplications.SystemAdministrator.ApplicationsPlugin.Common;
using NiceApplications.SystemAdministrator.Common;
using NiceApplications.UnifiedQuery.BaseQueryCommon;
using NiceApplications.UnifiedQuery.BaseQueryCommon.EntityOperation.Data;
using NiceApplications.UnifiedQuery.BaseQueryCommon.Executer;
using NiceApplications.UnifiedQuery.BaseQueryCommon.Executer.Data;
using NiceApplications.UnifiedQuery.BaseQueryCommon.Layout;
using NiceApplications.UnifiedQuery.BaseQueryCommon.Layout.Data;
using NiceApplications.UnifiedQuery.ContactCenterQueryCommon.EntityOperation;
using NiceApplications.UnifiedQuery.ContactCenterQueryCommon.EntityOperation.Data;
using NiceApplications.UnifiedQuery.ContactCenterQueryCommon.Executer;
using NiceApplications.UnifiedQuery.ContactCenterQueryCommon.Layout.Data;
using NiceApplications.UnifiedQuery.SharedQueryCommon.EntityOperation;
using NiceApplications.UnifiedQuery.SharedQueryCommon.Executer;
using NiceApplications.UnifiedQuery.SharedQueryCommon.Executer.Data;
using NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData;
using NiceApplications.UsersAdministrator.Common;
using NiceApplications.WinControls;
using NiceApplications.WorkFlow.Common;
using SoftwareFX.ChartFX;
using PrivilegeResults = NiceApplications.UnifiedQuery.BaseQueryCommon.PrivilegeResults;
using NiceApplications.SystemAdministrator.CentralAdministration.Common;
using NiceApplications.NotificationService.Common;
using Newtonsoft.Json;
using NiceApplications.EnrollmentService.Common;
using NiceApplications.Investigations.Common.Data;
using DevExpress.XtraGrid.Views.Grid;

namespace NiceApplications.NBAClient.InteractionQuery
{
    public class InteractionResults : SharedInteractionResults
    {
        #region constant values
        protected const int INTERACTION_ID_COLUMN = 0;
        protected const int INTERACTION_START_TIME_COLUMN = 1;
        protected const int INTERACTION_DURATION_COLUMN = 2;
        protected const int INITIATOR_USER_ID_COLUMN = 3;
        protected const int FIRST_NAME_COLUMN = 4;
        protected const int LAST_NAME_COLUMN = 5;
        protected const int SYSTEM_SCORE_COLUMN = 6;
        protected const int EXCITEMENT_COLUMN = 7;
        protected const int PRODUCTIVITY_COLUMN = 8;
        protected const int QUALITY_COLUMN = 9;
        protected const int FORMATTED_NAME_COLUMN = 10;
        protected const int SITE_ID_COLUMN = 11;
        protected const int SERVER_ID_COLUMN = 12;
        protected const int TYPE_COLUMN_NUMBER = 13;
        protected const int MAX_INTERACTIONS_PER_REQUEST = 100;

        protected const string SEGMENT_INTERACTION_QA_COLUMN = "nice_interactions.dbo.tblInteractionXX.bitInteractionQATypeID";
        protected const string CALL_INTERACTION_QA_COLUMN = "nice_interactions.dbo.tblContactXX.bitContactQATypeID";
        protected const string TASK_ID_COLUMN_NAME = "nice_interactions.dbo.tblInteractionsPublicFlagsXX.iTaskID";
        protected const string CHAT_MAX_RESPONSE_TIME_COLUMN = "nice_interactions.dbo.tblTextInteractionXX.biMaxResponseTime";
        protected const string CHAT_AVEREGE_RESPONSE_TIME_COLUMN = "nice_interactions.dbo.tblTextInteractionXX.biAverageResponseTime";
        protected const string SITE_ID = "nice_interactions.dbo.iSiteID";
        protected const string DURATION_COLUMN_SEGMENT = "nice_interactions.dbo.tblInteractionXX.biInteractionDuration";
        protected const string START_TIME_COLUMN_SEGMENT = "nice_interactions.dbo.tblInteractionXX.dtInteractionGMTStartTime";
        protected const string CUSTOMER_ID_COLUMN = "nice_interactions.dbo.tblReservedXX.nvcCustomerId";

        protected const string SURVEY_RESULT_ORIGINAL_INTERACTION_ID_COLUMN = "nice_interactions.dbo.tblFbkSurveyResultXX.iInteractionOriginalID";
        protected const string SURVEY_INTERACTION_ID_COLUMN = "nice_interactions.dbo.tblFbkSurveyResultXX.iInteractionID";
        protected const string INTERACTIONXX_INTERACTION_ID_COLUMN = "nice_interactions.dbo.tblInteractionXX.iInteractionID";
        protected const string INTERACTION_TYPE_COLUMN = "nice_interactions.dbo.tblInteractionXX.tiInteractionTypeID";
        protected const string FIZZBACK_SEGMENT_ID_COLUMN = "Segment Id";
        protected const string FIZZBACK_SITE_ID_COLUMN = "SiteId";
        protected const string FIZZBACK_SERVER_ID_COLUMN = "ServerId";
        protected const string FIZZBACK_INITIATOR_ID = "Segment Initiator User ID";
        protected const string FIZZBACK_SURVEY_RESULT_INTERACTION_ID = "Survey Result Interaction ID";

        //CCFP(AFA)
        private const string AFA_FRAUDSTER_ID = "nice_ca.dbo.tblEnrollmentFraudPreventionResultsXX.biFraudsterId";
        private const string AFA_VOICE_PRINT_TAG = "nice_ca.dbo.tblEnrollmentFraudPreventionResultsXX.biFraudsterVoicePrintId";
        private const string AFA_FRAUDSTER_SCORE = "nice_ca.dbo.tblEnrollmentFraudPreventionResultsXX.siScore";

        protected const string INTERACTION_TYPE_FOR_FIZZBACK = "5";
        protected const string WORD_DATA_COLUMN_NAME = "iWordId";
        protected const string BRELEVANT_DATA_COLUMN_NAME = "bRelevant";

        protected const string SCATTER_CHART_VIEW = "Scatter";
        protected const string TIME_CHART_VIEW = "Time";
        protected const string DURATION__CHART_VIEW = "Duration";
        protected const string QUANTITY_CHART_VIEW = "Quantity";

        protected const string strInvestigation = "Investigation";

        protected const string SEGMENT_ID_COLUMN_NAME = "Segment ID";
        protected const string SITE_ID_COLUMN_NAME = "SiteId";
        protected const string SEGMENT_START_TIME_COLUMN_NAME = "Segment Start Time";
        protected const string SEGMENT_DURATION_COLUMN_NAME = "Segment Duration";
        protected const string CUSTOMER_ID_COLUMN_NAME = "Customer Identifier";
        protected const string UKNOWN_CUSTOMER_ID = "Unknown";
        protected const string AFA_ALERT_TITLE = "Manual Fraud Prevention Alert";
        private const string SC_DATASET_NAME = "SuspeciousCalls";
        private const string SC_DATATABLE_INTERACTION_ID = "iInteractionId";
        private const string SC_DATATABLE_FRAUDSTER_ID = "vcFraudsterId";
        private const string SC_DATATABLE_CUSTOMER_ID = "nvcCustomerId";
        private const string SC_DATATABLE_SCORE = "siScore";
        private const string SC_DATATABLE_INTERACTION_SET_NUMBER = "vcInteractionSetNumber";
        private const string SC_DATATABLE_CONTACT_GMT_START_TIME = "dtContactGMTStartTime";
        private const string SC_DATATABLE_SITE_ID = "iSiteId";

        private const int NA_SCORE = -999999;
        #endregion // constant values

        #region Static variables

        private static bool m_bIsDebugMode = false;

        #endregion //Static variables

        #region Variable definitions



        #region GUI
        protected StyledButton btnEvaluateChart;
        protected StyledButton btnPlayChart;
        protected StyledButton analyze;
        protected StyledButton play;
        private Label lblChartResults;
        protected StyledButton btnRetrieve;
        private ContextMenu operationsMenu;
        protected MenuItem menuItemPlay;
        protected MenuItem menuItemPlayVideoAsVoice;
        protected MenuItem menuItemAnalyze;
        protected MenuItem menuItemRetrieve;
        protected MenuItem menuItemSendMail;
        protected MenuItem menuItemSave;
        protected MenuItem menuItemDeleteSavedItems;
        protected MenuItem menuItemPlayChain;
        protected MenuItem menuItemShowRelatedCalls;
        protected MenuItem menuItemCopyAppLauncherLink;
        protected StyledButton btncreatePackage;
        protected StyledButton btnCreateNPMPackage;
        protected StyledButton btnCreateClip;
        protected StyledButton btnMarkAsQM;
        protected MenuItem menuItemCreateCoaching;
        private MenuItem menuItemCreateNPMCoaching;
        protected MenuItem menuItemCreateClip;
        protected MenuItem menuItemMarkAsQm;
        protected MenuItem menuItemUserFlag;
        private MenuItem menuItemRemoveUserFlag;
        private MenuItem menuItemUserRedFlag;
        private MenuItem menuItemUserBlueFlag;
        private MenuItem menuItemUserGreenFlag;
        private MenuItem menuItemUserYellowFlag;
        private MenuItem menuItemUserOrangeFlag;
        private MenuItem menuItemUserPurpleFlag;
        protected InteractionDetails callInformation = null;
        private Splitter previewSplitter;
        private IContainer components = null;

        protected CenteredImageCustomRepository mobileStatusRepository;

        //InteractionChart
        InteractionChart interactionChart;
        bool isChartLoaded;

        #endregion // GUI

        #region Logic
        protected Timer previewTimer = new Timer();
        //protected int rowForPreview = -1;
        protected bool m_previewExist = false;
        private string m_loginUserFirstName = "";
        private string m_loginUserLastName = "";
        private bool m_privilegeForComment = false;
        private bool m_privilegeForOthersComment = false;
        private string m_interactionActiveView;
        protected ArrayList m_excitementPoint = new ArrayList();
        protected bool initializeCommentPrivilege = false;
        private BaseGridView gridView2;
        protected BaseGridControl segResults;
        protected bool callInformationFocused = false;
        protected bool segmentsSettingsChanged = true;
        protected StyledButton btnEvaluateAgent;
        protected StyledButton btnEvaluateAgentChart;
        protected StyledButton btnEvaluateCustomer;
        protected StyledButton btnCalibrate;
        protected StyledButton btnOpenEvaluation;
        protected MenuItem menuItemEvaluateAgent;
        protected MenuItem menuItemEvaluateCustomer;
        protected MenuItem menuItemCalibrate;
        protected MenuItem menuItemOpenEvaluation;
        protected StyledButton btnViewFeedback;
        protected StyledButton btnViewFizzback;
        protected MenuItem menuItemViewFeedback;
        protected MenuItem menuItemViewFizzback;
        protected bool completeSettingsChanged = true;
        private ImageList imageList1;
        protected MenuItem menuItemCreateCoachingWithEmptyEvaluation;
        protected MenuItem menuItemCreateCoachingWithEmptyCalibration;
        protected MenuItem menuItemSeparator1;
        protected MenuItem menuItemSeparator2;
        protected MenuItem menuItemSeparator3;
        protected MenuItem menuItemSeparator4;
        protected MenuItem menuItemSeparator5;
        protected MenuItem menuItemSeperator6;
        protected MenuItem menuItemSeparator7;
        protected StyledButton btnBusinessData;
        protected MenuItem menuItemBusinessData;
        protected MenuItem menuItemSetTaskFlag;
        private MenuItem menuItemNotReviewed;
        private MenuItem menuItemRemoveFromCategory;
        private MenuItem menuItemApproveForCategory;
        private MenuItem menuItemReviewed;
        private MenuItem menuItemFollowUp;
        protected StyledButton sttAnalyze;
        protected MenuItem menuItemSttTextViewer;
        protected MenuItem menuItemSttAnalyze;
        protected MenuItem menuItemPreview;
        protected MenuItem menuItemRequestPB;
        protected StyledButton btnPreview;
        protected StyledButton btnRequestPB;
        private CAFilterData caFilterData = null;
        protected StyledButton btnFindAudio;
        protected StyledButton btnExtendRetention;
        protected StyledButton btnViewRetentionRequests;
        protected MenuItem menuItemExtendRetention;
        protected MenuItem menuItemDCATrain;
        private DataTable m_freeTextWordsIDs = null;
        protected bool m_HidePlay = false;
        protected MenuItem menuItemLitigationHold;
        protected int m_LHOriginalWidth = 0;
        protected int m_btnBDOriginalWidth = 0;
        protected int m_SendManualAlertOriginalWidth = 0;
        protected StyledButton btnCustomerData;
        private MenuItem menuItemCustomerData;
        protected StyledButton styledSendManualAlert;
        protected MenuItem menuItemSendManualAlert;
        private int save_MouseMove_Mode = 0;
        private int play_MouseMove_Mode = 0;

        #region Enrollment
        //Ziv
        protected MenuItem menuItemSendInteractionsBackToEnrollment;
        protected MenuItem menuItemConfirmInteractionsEnrollmentStatus;
        #endregion
		private MenuItem menuItemExportInteractionId;
        protected MenuItem menuItemSaveAs;

        LongIdWithSiteAndServerAndUser[] m_textCallData;
        #endregion // Logic

        #endregion // Variable definitions

        #region Constructors and Initialization
        public InteractionResults(QueryContainer container)
            : base(container)
        {
            // This call is required by the Windows Form Designer.
            InitializeComponent();
            m_bIsDebugMode = Convert.ToBoolean(GetStartupVariable(NBA_DEBUG_MODE));
            //set fizzback operation controls            
            menuItemViewFizzback.Text = InteractionQueryContainer.InteractionResources.GetString("menuItemViewfizzbackText");
            toolTip1.SetToolTip(this.btnViewFizzback, InteractionQueryContainer.InteractionResources.GetString("btnViewFeedbackToolTip"));

            //saving menu button's width.
            m_SendManualAlertOriginalWidth = styledSendManualAlert.Width;
            m_LHOriginalWidth = btnLH.Width;
            m_btnBDOriginalWidth = btnBusinessData.Width;

            // Define the values for the type column ("", value, image index)
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem("", 0, -1));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(InteractionQueryContainer.InteractionResources.GetString("SCREEN"), 1, 1));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(InteractionQueryContainer.InteractionResources.GetString("VOICE"), 2, 0));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(InteractionQueryContainer.InteractionResources.GetString("VOICE_AND_SCREEN"), 3, 2));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("VERBATIM"), 100, 3));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("EMAIL"), 4, 4));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("CHAT"), 8, 5));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("WEB"), 16, 6));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("VIDEO"), 32, 7));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("VIDEO_AND_VOICE"), 34, 8));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("VIDEO_AND_SCREEN"), 33, 9));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("VIDEO_AND_VOICE_AND_SCREEN"), 35, 10));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("SMS"), 64, 11));
            this.middlePickImageRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("ORIGINAL_EMAIL"), 132, 4));//The mediaTypeID of the original mail
            //Will be always 132 (MailID 4 + OriginalMail ID 128) CR84288

            // Add buttons to license list
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Clips.ToString(), btnCreateClip);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Clips.ToString(), menuItemCreateClip);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Coaching.ToString(), btncreatePackage);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Coaching.ToString(), btnCreateNPMPackage);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Coaching.ToString(), menuItemCreateCoaching);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Coaching.ToString(), menuItemCreateNPMCoaching);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Coaching.ToString(), menuItemCreateCoachingWithEmptyEvaluation);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Coaching.ToString(), menuItemCreateCoachingWithEmptyCalibration);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_NIF.ToString(), btnViewFeedback);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_NIF.ToString(), menuItemViewFeedback);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnEvaluateAgent);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), menuItemEvaluateAgent);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnEvaluateCustomer);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), menuItemEvaluateCustomer);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnEvaluateAgentChart);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnCalibrate);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnOpenEvaluation);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), menuItemCalibrate);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnOpenEvaluation);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), menuItemOpenEvaluation);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), menuItemSeparator2);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnMarkAsQM);
            licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), menuItemMarkAsQm);
            //licenseButtons.Add(ApplicationsLicenseFeatures.NBA_Evaluation.ToString(), btnEvaluateCustomerChart);
            licenseButtons.Add(ApplicationsLicenseFeatures.IA_First_Call_Resolution_Module.ToString(), menuItemPlayChain);
            licenseButtons.Add(UserPrivilegeId.Play.ToString(), menuItemShowRelatedCalls);
            licenseButtons.Add(UserPrivilegeId.Play.ToString(), menuItemCopyAppLauncherLink);

            licenseButtons.Add(NBAPrivilegeId.AnalyzeOnDemand.ToString(), analyze);
            licenseButtons.Add(NBAPrivilegeId.AnalyzeOnDemand.ToString(), menuItemAnalyze);
            licenseButtons.Add(NBAPrivilegeId.TrainCallSegmentationAnalysis.ToString(), menuItemDCATrain);
            licenseButtons.Add(PlayerPrivilegeId.RetrieveInteractions.ToString(), btnRetrieve);
            licenseButtons.Add(PlayerPrivilegeId.RetrieveInteractions.ToString(), menuItemRetrieve);
            licenseButtons.Add(PlayerPrivilegeId.SaveEmailInteractions.ToString(), save);
            licenseButtons.Add(PlayerPrivilegeId.SaveEmailInteractions.ToString(), menuItemSave);
            licenseButtons.Add(PlayerPrivilegeId.SaveEmailInteractions.ToString(), btnChartSave);
            licenseButtons.Add(PlayerPrivilegeId.SaveEmailInteractions.ToString(), send);
            licenseButtons.Add(PlayerPrivilegeId.SaveEmailInteractions.ToString(), menuItemSendMail);
            licenseButtons.Add(PlayerPrivilegeId.SaveEmailInteractions.ToString(), btnChartSend);
            licenseButtons.Add(PlayerPrivilegeId.FindAudio.ToString(), btnFindAudio);
            licenseButtons.Add(InvestigationPrivilegeId.ViewApplicationResults.ToString() + strInvestigation, menuItemSetTaskFlag);
            licenseButtons.Add(NBAPrivilegeId.ViewTranscription.ToString(), menuItemSttAnalyze);
            licenseButtons.Add(NBAPrivilegeId.ViewTranscription.ToString(), sttAnalyze);
            licenseButtons.Add(NBAPrivilegeId.ViewTranscription.ToString(), menuItemSttTextViewer);
            licenseButtons.Add(UserPrivilegeId.RequiredManagerApproval.ToString(), btnRequestPB);
            //licenseButtons.Add(UserPrivilegeId.RequiredManagerApproval.ToString(), btnRequestPBChart);
            licenseButtons.Add(UserPrivilegeId.RequiredManagerApproval.ToString(), menuItemRequestPB);
            licenseButtons.Add(UserPrivilegeId.Play.ToString(), play);
            licenseButtons.Add(UserPrivilegeId.Play.ToString(), menuItemPlay);
            licenseButtons.Add(UserPrivilegeId.Play.ToString(), menuItemPlayVideoAsVoice);
            licenseButtons.Add(UserPrivilegeId.Play.ToString(), btnPlayChart);
            licenseButtons.Add(UserPrivilegeId.PreviewXSeconds.ToString(), btnPreview);
            //licenseButtons.Add(UserPrivilegeId.PreviewXSeconds.ToString(), btnPreviewChart);
            licenseButtons.Add(UserPrivilegeId.PreviewXSeconds.ToString(), menuItemPreview);
            licenseButtons.Add(NBAPrivilegeId.ExtendRetention.ToString(), btnExtendRetention);
            licenseButtons.Add(NBAPrivilegeId.ExtendRetention.ToString(), menuItemExtendRetention);
            licenseButtons.Add(NBAPrivilegeId.ExtendRetention.ToString(), btnViewRetentionRequests);
            licenseButtons.Add(NBAPrivilegeId.AddBusinessData.ToString(), btnBusinessData);
            licenseButtons.Add(NBAPrivilegeId.AddBusinessData.ToString(), menuItemBusinessData);
            licenseButtons.Add(NBAPrivilegeId.MarkAsQm.ToString(), btnMarkAsQM);
            licenseButtons.Add(NBAPrivilegeId.MarkAsQm.ToString(), menuItemMarkAsQm);
            licenseButtons.Add(NBAPrivilegeId.UsePreferences.ToString(), preferences);
            licenseButtons.Add(NBAPrivilegeId.UsePreferences.ToString(), btnGraphSettings);
            licenseButtons.Add(NBAPrivilegeId.SaveResults.ToString(), btnSaveAsTable);
            licenseButtons.Add(NBAPrivilegeId.PrintResults.ToString(), printTable);
            licenseButtons.Add(NBAPrivilegeId.PrintResults.ToString(), btnPrintGraph);

            // litigation hold
            licenseButtons.Add(NBAPrivilegeId.LockForLitigation.ToString(), btnLH);
            licenseButtons.Add(NBAPrivilegeId.LockForLitigation.ToString(), menuItemLitigationHold);

            // update litigation hold
            licenseButtons.Add(UserPrivilegeId.RemoveLockFromLitigationAfterEscalation.ToString(), btnUpdateLH);

            // AFA buttons
            licenseButtons.Add(NBAPrivilegeId.SendFraudPreventionAlert.ToString(), styledSendManualAlert);
            licenseButtons.Add(NBAPrivilegeId.SendFraudPreventionAlert.ToString(), menuItemSendManualAlert);
            
            licenseButtons.Add(NBAPrivilegeId.ConfirmRejectEnrollmentStatus.ToString(), menuItemSendInteractionsBackToEnrollment);
            licenseButtons.Add(NBAPrivilegeId.ConfirmRejectEnrollmentStatus.ToString(), menuItemConfirmInteractionsEnrollmentStatus);

            callInformationFocused = false;

            this.btnExportAllIds.Visible = true;

            Results.Visible = false;

            // Initializing the MenuExtender object, which provides
            // enhanced properties for context menus (images & fonts)
            this.menuExtender = new MenuExtender(this.components);
            this.menuExtender.Font = null;
            this.menuExtender.ImageList = this.imageList1;
            this.menuExtender.SystemFont = true;

            // Connecting images to menu items
            this.menuExtender.SetExtEnable(this.menuItemPlay, true);
            this.menuExtender.SetImageIndex(this.menuItemPlay, 0);
            this.menuExtender.SetExtEnable(this.menuItemPlayVideoAsVoice, true);
            this.menuExtender.SetImageIndex(this.menuItemPlayVideoAsVoice, 0);
            this.menuExtender.SetExtEnable(this.menuItemEvaluateAgent, true);
            this.menuExtender.SetImageIndex(this.menuItemEvaluateAgent, 1);
            this.menuExtender.SetExtEnable(this.menuItemEvaluateCustomer, true);
            this.menuExtender.SetImageIndex(this.menuItemEvaluateCustomer, 2);
            this.menuExtender.SetExtEnable(this.menuItemCalibrate, true);
            this.menuExtender.SetImageIndex(this.menuItemCalibrate, 3);
            this.menuExtender.SetExtEnable(this.menuItemOpenEvaluation, true);
            this.menuExtender.SetImageIndex(this.menuItemOpenEvaluation, 47);
            this.menuExtender.SetExtEnable(this.menuItemCreateCoaching, true);
            this.menuExtender.SetImageIndex(this.menuItemCreateCoaching, 4);
            this.menuExtender.SetExtEnable(this.menuItemCreateNPMCoaching, true);
            this.menuExtender.SetImageIndex(this.menuItemCreateNPMCoaching, 44);
            this.menuExtender.SetExtEnable(this.menuItemCreateCoachingWithEmptyCalibration, true);
            this.menuExtender.SetImageIndex(this.menuItemCreateCoachingWithEmptyCalibration, 22);
            this.menuExtender.SetExtEnable(this.menuItemCreateCoachingWithEmptyEvaluation, true);
            this.menuExtender.SetImageIndex(this.menuItemCreateCoachingWithEmptyEvaluation, 23);
            this.menuExtender.SetExtEnable(this.menuItemCreateClip, true);
            this.menuExtender.SetImageIndex(this.menuItemCreateClip, 5);
            this.menuExtender.SetExtEnable(this.menuItemViewFeedback, true);
            this.menuExtender.SetImageIndex(this.menuItemViewFeedback, 6);
            this.menuExtender.SetExtEnable(this.menuItemViewFizzback, true);
            this.menuExtender.SetImageIndex(this.menuItemViewFizzback, 6);
            this.menuExtender.SetExtEnable(this.menuItemSendMail, true);
            this.menuExtender.SetImageIndex(this.menuItemSendMail, 7);
            this.menuExtender.SetExtEnable(this.menuItemSave, true);
            this.menuExtender.SetImageIndex(this.menuItemSave, 8);
            this.menuExtender.SetExtEnable(this.menuItemSaveAs, true);
            this.menuExtender.SetImageIndex(this.menuItemSaveAs, 48);
            this.menuExtender.SetExtEnable(this.menuItemMarkAsQm, true);
            this.menuExtender.SetImageIndex(this.menuItemMarkAsQm, 9);
            this.menuExtender.SetExtEnable(this.menuItemAnalyze, true);
            this.menuExtender.SetImageIndex(this.menuItemAnalyze, 10);
            this.menuExtender.SetExtEnable(this.menuItemDCATrain, true);
            this.menuExtender.SetImageIndex(this.menuItemDCATrain, 40);
            this.menuExtender.SetExtEnable(this.menuItemRetrieve, true);
            this.menuExtender.SetImageIndex(this.menuItemRetrieve, 11);
            this.menuExtender.SetExtEnable(this.menuItemDeleteSavedItems, true);
            this.menuExtender.SetImageIndex(this.menuItemDeleteSavedItems, 12);
            this.menuExtender.SetExtEnable(this.menuItemBusinessData, true);
            this.menuExtender.SetImageIndex(this.menuItemBusinessData, 21);
            this.menuExtender.SetExtEnable(this.menuItemSttAnalyze, true);
            this.menuExtender.SetImageIndex(this.menuItemSttAnalyze, 34);
            this.menuExtender.SetExtEnable(this.menuItemSttTextViewer, true);
            this.menuExtender.SetImageIndex(this.menuItemSttTextViewer, 35);
            this.menuExtender.SetExtEnable(this.menuItemPreview, true);
            this.menuExtender.SetImageIndex(this.menuItemPreview, 36);
            this.menuExtender.SetExtEnable(this.menuItemRequestPB, true);
            this.menuExtender.SetImageIndex(this.menuItemRequestPB, 37);
            this.menuExtender.SetExtEnable(this.menuItemShowRelatedCalls, true);
            this.menuExtender.SetImageIndex(this.menuItemShowRelatedCalls, 45);
            this.menuExtender.SetExtEnable(this.menuItemCopyAppLauncherLink, true);
            this.menuExtender.SetImageIndex(this.menuItemCopyAppLauncherLink, 49);
            this.menuExtender.SetExtEnable(this.menuItemPlayChain, true);
            this.menuExtender.SetImageIndex(this.menuItemPlayChain, 41);
            this.menuExtender.SetExtEnable(this.menuItemCustomerData, true);
            this.menuExtender.SetImageIndex(this.menuItemCustomerData, 0);
            this.menuExtender.SetExtEnable(this.menuItemSendManualAlert, true);
            this.menuExtender.SetImageIndex(this.menuItemSendManualAlert, 43);
            this.menuExtender.SetExtEnable(this.menuItemSendInteractionsBackToEnrollment, true);//Ziv
            this.menuExtender.SetImageIndex(this.menuItemSendInteractionsBackToEnrollment, 43);//Ziv
            this.menuExtender.SetExtEnable(this.menuItemConfirmInteractionsEnrollmentStatus, true);//Ziv
            this.menuExtender.SetImageIndex(this.menuItemConfirmInteractionsEnrollmentStatus, 43);//Ziv
            this.menuExtender.SetImageIndex(this.menuItemExportInteractionId, 46);
            this.menuExtender.SetExtEnable(this.menuItemExportInteractionId, true);			

            //user flags
            this.menuExtender.SetExtEnable(this.menuItemUserFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserFlag, 13);
            this.menuExtender.SetExtEnable(this.menuItemRemoveUserFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemRemoveUserFlag, 14);
            this.menuExtender.SetExtEnable(this.menuItemUserRedFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserRedFlag, 15);
            this.menuExtender.SetExtEnable(this.menuItemUserBlueFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserBlueFlag, 16);
            this.menuExtender.SetExtEnable(this.menuItemUserYellowFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserYellowFlag, 17);
            this.menuExtender.SetExtEnable(this.menuItemUserGreenFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserGreenFlag, 18);
            this.menuExtender.SetExtEnable(this.menuItemUserOrangeFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserOrangeFlag, 19);
            this.menuExtender.SetExtEnable(this.menuItemUserPurpleFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemUserPurpleFlag, 20);

            //task flags - pop up menu
            this.menuExtender.SetExtEnable(this.menuItemNotReviewed, true);
            this.menuExtender.SetImageIndex(this.menuItemNotReviewed, 24);
            this.menuExtender.SetExtEnable(this.menuItemRemoveFromCategory, true);
            this.menuExtender.SetImageIndex(this.menuItemRemoveFromCategory, 31);
            this.menuExtender.SetExtEnable(this.menuItemApproveForCategory, true);
            this.menuExtender.SetImageIndex(this.menuItemApproveForCategory, 25);
            this.menuExtender.SetExtEnable(this.menuItemSetTaskFlag, true);
            this.menuExtender.SetImageIndex(this.menuItemSetTaskFlag, 30);
            this.menuExtender.SetExtEnable(this.menuItemReviewed, true);
            this.menuExtender.SetImageIndex(this.menuItemReviewed, 32);
            this.menuExtender.SetExtEnable(this.menuItemFollowUp, true);
            this.menuExtender.SetImageIndex(this.menuItemFollowUp, 33);

            //extend retention
            this.menuExtender.SetExtEnable(this.menuItemExtendRetention, true);
            this.menuExtender.SetImageIndex(this.menuItemExtendRetention, 38);

            //litigation hold
            this.menuExtender.SetExtEnable(this.menuItemLitigationHold, true);
            this.menuExtender.SetImageIndex(this.menuItemLitigationHold, 42);

            //Remove customer entity
            this.tableViewCommandPanel.Controls.Remove(this.btnCustomerData);//CUSTOMER_ENTITY_SHUTDOWN
            this.menuItemCustomerData.Visible = false;//CUSTOMER_ENTITY_SHUTDOWN

            SetTabIndex();
        }

        /// <summary>
        /// This method plays fizzback from interactions
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnViewFizzback_Click(object sender, EventArgs e)
        {
            // Get the selected rows
            LongIdWithSiteAndServer[] elementsData;
            try
            {
                elementsData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }
            // Check if there is any row selected
            if (elementsData.Length == 0)
                return;

            //requested columns
            var columns = new[] { SURVEY_RESULT_ORIGINAL_INTERACTION_ID_COLUMN, SURVEY_INTERACTION_ID_COLUMN };
            //create criteria
            CriteriaData criteria = new CriteriaData(OutputType.Interaction)
            {
                SearchMode = m_searchMode.ToString(),
                TopMaxResults = 1500,
                RequestedColumn = columns
            };
            criteria.AddCriteriaTag();


            //add general filter
            FilterCriteriaData generalFilter =
                FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.ConditionType,
                                                                (int)FilterType.FreeExpressionInteractionFilter);
            ExpressionBuilderEx expressionBuilder = new ExpressionBuilderEx();
            //force join on original interaction id.
            ExpressionBuilderEx.ExpressionLine expression = new ExpressionBuilderEx.ExpressionLine(BindingOperatorType.And,
            SURVEY_RESULT_ORIGINAL_INTERACTION_ID_COLUMN, LogicOperatorType.GreatThan, "0");
            expressionBuilder.ExpressionLines.Add(expression);
            generalFilter.ConditionFilterData.Expression.InnerXml = expressionBuilder.CreateXmlTree().InnerXml;
            //add known elemnts filter - find specific sets of interactionXX
            FilterCriteriaData knownElementsFilter =
                FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.KnownElementsType,
                                                                (int)FilterType.InteractionKnownElements);
            knownElementsFilter.KnownElementsFilterData.LongKnownElementsList = elementsData;

            criteria.UpdateFilter(knownElementsFilter);
            criteria.UpdateFilter(generalFilter);

            IQueryExecuterSystem queryExecuterSystem = GetQueryExecuterSystem();
            DataSet queryResults = queryExecuterSystem.RunCriteria(criteria.InnerXml, RemotingQueryTypes.Local);

            //check if there is any fizzback
            if (queryResults.Tables[0].Rows.Count == 0)
            {
                String msg = InteractionQueryContainer.InteractionResources.GetString("CANT_PERFORM_VIEW_FIZZBACK");
                StyledMessageBoxEx.ShowInfo(StyledMessageBoxEx.MessageCategory.Information, msg, this);
            }
            else
            {
                var fizzbackData = new LongIdWithSiteAndServer[queryResults.Tables[0].Rows.Count];
                for (int i = 0; i < queryResults.Tables[0].Rows.Count; i++)
                {
                    string interactionId = queryResults.Tables[0].Rows[i][FIZZBACK_SURVEY_RESULT_INTERACTION_ID].ToString();
                    int fizzbackSiteId = int.Parse(queryResults.Tables[0].Rows[i][FIZZBACK_SITE_ID_COLUMN].ToString());
                    int fizzbackServerId = int.Parse(queryResults.Tables[0].Rows[i][FIZZBACK_SERVER_ID_COLUMN].ToString());

                    fizzbackData[i] = new LongIdWithSiteAndServer(fizzbackSiteId, fizzbackServerId, long.Parse(interactionId));
                }

                //requested columns
                columns = new[] { INTERACTIONXX_INTERACTION_ID_COLUMN, DataEntities.INITIATOR_USER_ID_COLUMN_NAME };
                //build the criteria data with the category filter
                criteria = new CriteriaData(OutputType.Interaction)
                {
                    SearchMode = QuerySearchMode.Segments.ToString(),
                    TopMaxResults = 1500,
                    RequestedColumn = columns
                };

                criteria.AddCriteriaTag();

                //add known elemnts filter
                knownElementsFilter =
                    FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.KnownElementsType,
                                                                    (int)FilterType.InteractionKnownElements);
                knownElementsFilter.KnownElementsFilterData.LongKnownElementsList = fizzbackData;
                criteria.UpdateFilter(knownElementsFilter);
                //add media type fizzabck
                FilterCriteriaData mediaTypeFilter = FilterCriteriaDataFactory.GetFilterCriteriaData(
                        FilterCategory.ConditionType, (int)FilterType.InteractionTypeFilter);
                var mediaTypeExpression = new ExpressionBuilder();
                mediaTypeExpression.AddExpressionRow(INTERACTION_TYPE_COLUMN,
                                            new ColumnValue(INTERACTION_TYPE_FOR_FIZZBACK), LogicOperator.Equal,
                                            BindingOperator.And);

                // Build the filter expression
                mediaTypeFilter.ConditionFilterData.Expression.InnerXml = mediaTypeExpression.BuildExpression().InnerXml;
                criteria.UpdateFilter(mediaTypeFilter);


                queryExecuterSystem = GetQueryExecuterSystem();
                queryResults = queryExecuterSystem.RunCriteria(criteria.InnerXml, RemotingQueryTypes.Local);



                // Get the selected rows
                LongIdWithSiteAndServerAndUser[] callData = new LongIdWithSiteAndServerAndUser[queryResults.Tables[0].Rows.Count];
                for (int i = 0; i < queryResults.Tables[0].Rows.Count; i++)
                {
                    string fizzbackInteractionId = queryResults.Tables[0].Rows[i][FIZZBACK_SEGMENT_ID_COLUMN].ToString();
                    int fizzbackSiteId = int.Parse(queryResults.Tables[0].Rows[i][FIZZBACK_SITE_ID_COLUMN].ToString());
                    int fizzbackServerId = int.Parse(queryResults.Tables[0].Rows[i][FIZZBACK_SERVER_ID_COLUMN].ToString());
                    int fizzbackUserId = int.Parse(queryResults.Tables[0].Rows[i][FIZZBACK_INITIATOR_ID].ToString());

                    callData[i] =
                        new LongIdWithSiteAndServerAndUser(fizzbackSiteId, fizzbackServerId,
                            long.Parse(fizzbackInteractionId), fizzbackUserId);
                }
                PlayCalls(callData, QuerySearchMode.Segments);
                UpdateTaskFlagAfterPlayFromGrid();
            }
        }



        public void InitSharedInteractionResults()
        {
            base.Init();
        }

        /// <summary>
        /// Init the result panel.
        /// </summary>
        override public void Init()
        {
            // Initiate base results
            base.Init();
            interactionChart = new InteractionChart(QuerySearchMode.Segments);
            interactionChart.PerformChartOperation += new PerformChartOperationHandler(PlayChartItem);
            isChartLoaded = false;

            m_displayVisualization = CheckLicensingFeatures(ApplicationsLicenseFeatures.NBA_Visualization);
            m_previewExist = CheckLicensingFeatures(ApplicationsLicenseFeatures.NBA_CallPreview);
            if (m_displayVisualization == false)
                graphView.Hide();
            if (m_previewExist == true)
            {
                previewTimer.Tick += new EventHandler(previewTimer_Tick);
                callInformation.SaveComment += new SaveCommentHandler(SaveCommentsToDB);
                callInformation.LoadCommentsFromDB += new LoadCommentDataHandler(LoadComments);
                callInformation.UpdateParticipants += new UpdateParticipantDataHandler(LoadParticipantsFromDB);
                callInformation.LoadPreviewData += new LoadPreviewDataHandler(LoadPreviewData);
                callInformation.LoadRecordingData += new LoadRecordingDataHandler(LoadRecordings);
                callInformation.LoadInteractions += new LoadInteractionsDataHandler(LoadInteractions);
                callInformation.LoadWordsFromDB += new LoadWordsDataHandler(LoadWords);
                callInformation.LoadSpeakersFromDB += new LoadSpeakersDataHandler(LoadSpeakers);
                callInformation.LoadCustomerEnrollmentsFromDB += new LoadCustomerEnrollmentsDataHandler(LoadCustomerEnrollments);
                callInformation.LoadWebFromDB += new LoadWebDataHandler(LoadWeb);
                callInformation.LoadExceptionsFromDB += new LoadExceptionsDataHandler(LoadExceptions);
                callInformation.InteractionTabFocused += new InteractionTabFocusedHandler(CallInformationFocused);
                callInformation.InteractionTabDblClick += new InteractionGridDblClickHandler(CallInformationDblClick);
                callInformation.InteractionWasClicked += new CustomerEnrollmentsTab.InteractionWasClickedHandler(callInformation_InteractionWasClicked);
                callInformation.SaveButtonWasClicked +=new CustomerEnrollmentsTab.AdjustCustomerVPButtonWasClickedHandler(callInformation_SaveButtonWasClicked);
				callInformation.LoadCategoriesData += new LoadCategoriesDataHandler(LoadCategoriesPreviewData);

                callInformation.InteractionTabCallOperationActivate += new InteractionTabCallActionHandler(CallInformationCallOperationActivate);
                callInformation.UpdateSelectedRow += new UpdateSelectedRowHandler(callInformation_UpdateSelectedRow);
                callInformation.PlayCallFromCategoriesTab += new PlayCallFromCategoriesTabHandler(callInformation_PlayCallFromCategoriesTab);
                callInformation.ViewCategoryResults += new ViewCategoriesResultsHandler(callInformation_ViewCategoryResults);
            }

            //Initialize default view Data member
            m_interactionActiveView = ((InteractionUserSettingsData)GetUserSettings()[OutputType.Interaction]).DefaultView;

            if (m_interactionActiveView == GRID_VIEW)
            {
                tableView_Click(this, null);
            }
            else
            {
                graphView.Selected = true;
                graphView_Click(this, null);
            }

            // State of preview panel
            callInformation.Dock = DockStyle.Bottom;
            callInformation.Hide();

            // TODO: fix the sticky mode logic
            // Open if sticky mode is true
            if (((InteractionUserSettingsData)GetUserSettings()[OutputType.Interaction]).InteractionStickMode)
            {
                OpenCallInformationPanel();
            }
            else
            {
                callInformation.Hide();
            }

            //Scoring columns
            if (!m_scoringColumns.Contains(DataEntities.SCORE_COLUMN_NAME))
                m_scoringColumns.Add(columnsDetails.ConvertToAlias(DataEntities.SCORE_COLUMN_NAME));
            if (!m_scoringColumns.Contains(DataEntities.EVALUATION_SCORE))
                m_scoringColumns.Add(columnsDetails.ConvertToAlias(DataEntities.EVALUATION_SCORE));
            if (!m_scoringColumns.Contains(DataEntities.CALIBRATION_SCORE))
                m_scoringColumns.Add(columnsDetails.ConvertToAlias(DataEntities.CALIBRATION_SCORE));
            if (!m_scoringColumns.Contains(DataEntities.FEEDBACK_SCORE_COLUMN_NAME))
                m_scoringColumns.Add(columnsDetails.ConvertToAlias(DataEntities.FEEDBACK_SCORE_COLUMN_NAME));
            if (!m_scoringColumns.Contains(DataEntities.FEEDBACK_QUESTION_SCORE_COLUMN_NAME))
                m_scoringColumns.Add(columnsDetails.ConvertToAlias(DataEntities.FEEDBACK_QUESTION_SCORE_COLUMN_NAME));
            if (!m_scoringColumns.Contains(DataEntities.EVALUATION_BASIC_SCORE))
                m_scoringColumns.Add(columnsDetails.ConvertToAlias(DataEntities.EVALUATION_BASIC_SCORE));

            //Feedback columns
            if (!m_feedbackColumns.Contains(DataEntities.FEEDBACK_SCORE_COLUMN_NAME))
                m_feedbackColumns.Add(columnsDetails.ConvertToAlias(DataEntities.FEEDBACK_SCORE_COLUMN_NAME));
            if (!m_feedbackColumns.Contains(DataEntities.FEEDBACK_QUESTION_SCORE_COLUMN_NAME))
                m_feedbackColumns.Add(columnsDetails.ConvertToAlias(DataEntities.FEEDBACK_QUESTION_SCORE_COLUMN_NAME));

            Playback.TextPlayer.TextInteractionsViewer.Init(WorkAreaBase.LoginToken);

            System.Collections.Generic.List<Control> stylButtonList = GetAllChildControls(this);
            foreach (Control ctr in stylButtonList)
            {
                ctr.KeyDown -= new KeyEventHandler(InteractionResults_KeyDown);
                ctr.KeyDown += new KeyEventHandler(InteractionResults_KeyDown);
        }      

        }      

        void callInformation_ViewCategoryResults(int taskID,string categoryName)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Get category data from insight manager
                Investigations.Common.IFacadeFactory investigationsFactory = WorkAreaBase.GetInterface(typeof(Investigations.Common.IFacadeFactory), ResourceType.Investigation)
                                                                                                                                    as Investigations.Common.IFacadeFactory;
                Investigations.Common.IInvestigationsSystem investigationSystem = investigationsFactory.GetInvestigationSystem(WorkAreaBase.LoginToken);
                TasksData investigationData = investigationSystem.GetTask(taskID);

                if (investigationData == null || investigationData.tblTaskData.Rows.Count < 1)
                {
                    throw new Exception("Cannot view category results. the returned investigationData is empty or null");
                }

                // Build category criteria data (the same criteria when redirecting from insight)
                CriteriaData criteriaData = Investigations.Common.InvestigationQueryHelper.BuildCriteriaForResults(investigationData,
                                                                                                                   null,
                                                                                                                   -1,
                                                                                                                   OutputType.Interaction,
                                                                                                                   true);

                // Get user settings
                Hashtable settingsData = GetUserSettings();
                BaseUserSettingsData settings = (BaseUserSettingsData)settingsData[OutputType.Interaction];

                // Init the requested columns from the user default settings
                if (criteriaData.RequestedColumn == null || criteriaData.RequestedColumn.Length == 0)
                {
                    string[] requestedColumns = settings.GetGridColumns(QuerySearchMode.Segments, settings.GetDefaultQueryId);
                    criteriaData.ReplaceRequestedColumns(requestedColumns);
                }

                // Init the top max value from the user default settings
                if (criteriaData.TopMaxResults < 1)
                {
                    string strTopMax = settings.GetGridColumnParamaters(QuerySearchMode.Segments, settings.GetDefaultQueryId, ColumnsParameters.TopMax);
                    criteriaData.TopMaxResults = Convert.ToInt32(strTopMax);
                }

                // Build query title
                string queryTitle = InteractionResources.CATEGORY + ": " + categoryName;

                // Change the mouse cursor to normal before running the query so the user will be able to click "Cancel"
                Cursor.Current = Cursors.Default;

                // Run the query
                m_queryContainer.OnRunExternalCriteria(criteriaData, queryTitle, this);
            }
            catch (Exception exp)
            {
                HandleException(exp);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }


        /// Play Interaction from the categories tab
        /// </summary>
        /// <param name="callID"></param>
        /// <param name="taskID"></param>
        void callInformation_PlayCallFromCategoriesTab(LongIdWithSiteAndServerAndUser callID, int taskID, QuerySearchMode searchMode)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Category ID
                int[] taskIds = { taskID };

                // Selected interaction with site , server and user
                LongIdWithSiteAndServerAndUser[] calls = new LongIdWithSiteAndServerAndUser[1];
                calls[0] = callID;

                // Play selected 
                PlayCalls(calls, searchMode, taskIds);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        #endregion // Constructors and Initialization

        #region Properties

        public CAFilterData CAFilterData
        {
            get
            {
                return caFilterData;
            }
            set
            {
                caFilterData = value;
            }
        }

        static public NiceApplications.WorkFlow.Common.IPBOFacadeFactory PBOFacadeFactory
        {
            get
            {
                return GetInterface(typeof(NiceApplications.WorkFlow.Common.IPBOFacadeFactory), ResourceType.PlaybackMediaServer, m_bIsDebugMode) as NiceApplications.WorkFlow.Common.IPBOFacadeFactory;
            }
        }
        override protected BaseGridView GridView
        {
            get
            {
                if (m_searchMode == QuerySearchMode.CompleteCall)
                    return gridView1; // gridView1 will be for Completed Calls
                else
                    return gridView2;// gridView2 will be for SegmentCalls
            }
        }

        protected override BaseGridControl Results
        {
            get
            {
                if (m_searchMode == QuerySearchMode.CompleteCall)
                    return results;   // results will be for Completed Calls
                else
                    return segResults;// segResults will be for SegmentCalls
            }
        }


        public override string ActiveView
        {
            get
            {
                return m_interactionActiveView;
            }
        }

        public DataTable FreeTextWordsIDs
        {
            get
            {
                return m_freeTextWordsIDs;
            }
            set
            {
                m_freeTextWordsIDs = value;
            }
        }
        #region Properties
        private static OutputType CurrentOutputType
        {
            get
            {
                return OutputType.Interaction;
            }
        }
        #endregion Properties

        public override bool IsAnyAudioAnalysisLicenseExists()
        {
            return InteractionQueryContainer.PhoneticsFeatures ||
                   InteractionQueryContainer.WordSpottingFeatures ||
                   InteractionQueryContainer.SpeechToTextFeatures ||
                   InteractionQueryContainer.EmotionAnalysisFeatures;
        }

        /// <summary>
        /// This method run the query result - RunQuery, this is required fro the derived class of interaction results
        /// </summary>
        /// <param name="criteriaData"></param>
        /// <param name="queryName"></param>
        protected void RunBaseQuery(CriteriaData criteriaData, string queryName)
        {
            base.RunQuery(criteriaData, queryName);
        }

        #endregion // Properties

        #region Public methods
        /// <summary>
        /// Run the search query
        /// </summary>
        /// <param name="criteriaData">Query criteria</param>
        /// <param name="queryName"></param>
        override public void RunQuery(CriteriaData criteriaData, string queryName)
        {
            base.RunQuery(criteriaData, queryName);

            // Save the last search mode
            QuerySearchMode lastSearchMode = m_searchMode;
            // Set the new search mode
            m_searchMode = DataEntities.EnumerateSearchMode(criteriaData.SearchMode);

            // Change Grid View acording to search type
            if (m_searchMode != lastSearchMode)
                if (m_searchMode == QuerySearchMode.CompleteCall)
                {
                    results.Visible = true;
                    segResults.Visible = false;
                    segResults.DataSource = null;
                    HideButtons(licenseButtons.GetValues(NBAPrivilegeId.AddBusinessData.ToString()));

                    // hiding 'extend retention' button - relevant only for segments
                    btnExtendRetention.Width = 0;

                    // hide 'litigation hold' button on complete call mode
                    btnLH.Width = 0;

                    // hide 'manual alert' button on complete call mode
                    styledSendManualAlert.Width = 0;
                }
                else
                {
                    results.Visible = false;
                    results.DataSource = null;
                    segResults.Visible = true;
                    System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InteractionResults));
                    resources.ApplyResources(this.btnBusinessData, "btnBusinessData");

                    if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.AddBusinessData))
                    {
                        HideButtons(licenseButtons.GetValues(NBAPrivilegeId.AddBusinessData.ToString()));
                    }
                    else
                    {
                        menuItemBusinessData.Visible = true;
                        btnBusinessData.Visible = true;
                        btnBusinessData.Width = m_btnBDOriginalWidth;
                    }

                    // show 'Extend Retention' button is there is a license & privilege
                    if (InteractionQueryContainer.ExtendRetentionFeatures && InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ExtendRetention))
                    {
                        btnExtendRetention.Width = btnViewRetentionRequests.Width;
                    }

                    // show 'Litigation Hold' button is there is a license & privilege
                    if (InteractionQueryContainer.LitigationHoldFeatures && InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.LockForLitigation))
                    {
                        btnLH.Width = m_LHOriginalWidth;
                    }

                    // show 'manual alert' button if there is a license & privilege
                    if (InteractionQueryContainer.ContactCenterFraudPreventionFeatures && InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.SendFraudPreventionAlert))
                    {
                        styledSendManualAlert.Width = m_SendManualAlertOriginalWidth;
                    }
                }

            if (m_interactionActiveView == GRID_VIEW)
            {
                CloseDetailsPane();
                RunQueryForGrid();
            }
            else
            {
                RunQueryForChart();
            }
        }

        protected override CenteredImageCustomRepository GetCenteredImageCustomRepository(string columnName)
        {

            if (columnName == columnsDetails.ConvertToAlias(DEVICE_TYPE_ID))
            {
                return this.mobileStatusRepository;
            }
            return base.GetCenteredImageCustomRepository(columnName);
        }

        override protected void tableView_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                tableView.Selected = true;

                m_interactionActiveView = GRID_VIEW;
                base.tableView_Click(sender, e);
                //Select Filter pane
                Results.Select();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }


        override protected void OnUpdateQueryResultsForChart()
        {
            base.OnUpdateQueryResultsForChart();

            if (m_queryChartResults == null || m_queryChartResults.Tables[0] == null)
            {
                // no results
                return;
            }

            // set output type
            //interactionChart.GraphOutputType = OutputType.Interaction;

            // Fill the chart
            PopulateChart();
        }

        override protected void CloseDetailsPane()
        {
            if (callInformation.Visible)
                callInformation.Hide();
        }

        public void PlayCallList(LongIdWithSiteAndServerAndUser[] calls)
        {
            this.PlayCalls(calls, this.m_searchMode);

        }

        /// <summary>
        /// Register the AddGridToolTip method
        /// to the MouseMove event of the GridView object
        /// so that the ToolTip will appear on the grid
        /// </summary>
        override protected void RegisterToMouseMoveEvent()
        {
            //register the base GridView Object
            base.RegisterToMouseMoveEvent();
            //register the InteractionResults 2nd GridView Object
            this.gridView2.MouseMove += new MouseEventHandler(AddGridToolTip);
        }
        // Clear columns in grid
        protected override void ClearGridColumns()
        {
            gridView1.Columns.Clear();
            gridView2.Columns.Clear();
            segResults.AccessibleDescription = string.Empty;
        }

        protected override void ClearGraph()
        {
            base.ClearGraph();
            lblChartResults.Text = "";
            lblQueryName.Text = "";
        }

        public override void ClearGrid()
        {
            base.ClearGrid();

            if (callInformation != null)
            {
                callInformation.ClosePanel();
            }
        }

        #endregion // Public methods

        #region Override Methods
        protected override void OnUpdateQueryResultsForGrid()
        {
            base.OnUpdateQueryResultsForGrid();
            callInformation.Hide();
            segResults.Focus();
        }
        protected override DataTable AddRecordsType(DataTable table)
        {
            // Do nothing if column type already exist
            if (table.Columns.Contains(TYPE_COLUMN_NAME))
                return table;

            if (table.Columns.Contains(columnsDetails.ConvertToAlias(DataEntities.INTERACTION_MEDIA_TYPE_COLUMN)))
                table.Columns[columnsDetails.ConvertToAlias(DataEntities.INTERACTION_MEDIA_TYPE_COLUMN)].ColumnName = TYPE_COLUMN_NAME;
            else if (table.Columns.Contains(columnsDetails.ConvertToAlias(DataEntities.CONTACT_MEDIA_TYPE_COLUMN)))
                table.Columns[columnsDetails.ConvertToAlias(DataEntities.CONTACT_MEDIA_TYPE_COLUMN)].ColumnName = TYPE_COLUMN_NAME;
            else
            {
                // Create column for representing the type
                DataColumn typeColumn = new DataColumn(TYPE_COLUMN_NAME, Type.GetType("System.Int32"));

                // Set value to default
                typeColumn.DefaultValue = "0";
                typeColumn.Expression = "0";

                // Add the column to the table
                table.Columns.Add(typeColumn);
            }

            return table;
        }
        protected override void HandleSpecialColumns()
        {
            base.HandleSpecialColumns();

            string strUserIDColumnName = columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.FEEDBACK_USER_ID_COLUMN_NAME);
            string strInteractionIDColumnName = columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.FEEDBACK_INTERACTION_ID_COLUMN_NAME);
            GridColumn userIDColumn = GridView.Columns.ColumnByFieldName(strUserIDColumnName);
            GridColumn interactionIDColumn = GridView.Columns.ColumnByFieldName(strInteractionIDColumnName);
            //if column "Feedback User Id" or "Feedback Interaction Id" exists in the grid view then edit it with the ImageBehindTextCustomRepository
            if (userIDColumn != null || interactionIDColumn != null)
            {
                ImageBehindTextCustomRepository columnReposit = new ImageBehindTextCustomRepository();
                columnReposit.BorderStyle = BorderStyles.NoBorder;
                columnReposit.AllowFocused = false;
                columnReposit.ReadOnly = true;
                columnReposit.ShowDropDown = ShowDropDown.Never;
                columnReposit.Buttons.Clear();

                if (userIDColumn != null)
                {
                    SetColumnSortMode(userIDColumn);
                    if ((userIDColumn = GridView.Columns.ColumnByFieldName(strUserIDColumnName)) != null)
                    {
                        userIDColumn.ColumnEdit = columnReposit;
                    }
                }

                if ((interactionIDColumn = GridView.Columns.ColumnByFieldName(strInteractionIDColumnName)) != null)
                {
                    interactionIDColumn.ColumnEdit = columnReposit;
                }
            }

            HandleExpirationDateColumns();
            HandleChatDurationColumn();
            HandleParticipantDeviceColumn();
        }

        private void HandleParticipantDeviceColumn()
        {

            string strParticipantDeviceColumnName = columnsDetails.ConvertToAliasAndReplaceComma(DEVICE_TYPE_ID);
            GridColumn ParticipantDeviceColumnNameColumn = GridView.Columns.ColumnByFieldName(strParticipantDeviceColumnName);

            //if column exists in the grid view then edit it with the RepositoryItemPickImage
            if (ParticipantDeviceColumnNameColumn != null)
            {
                // init image repository
                mobileStatusRepository = new CenteredImageCustomRepository();

                mobileStatusRepository.SmallImages = sharedImageList;
                mobileStatusRepository.LargeImages = sharedImageList;

                mobileStatusRepository.Items.Add(new ImageComboBoxItem(QueryClientCommonDataEntities.CommonResources.GetString("MOBILE_DEVICE"), (int)SwitchDeviceType.MOBILE, 36));

                // Remove the filter option
                ParticipantDeviceColumnNameColumn.OptionsFilter.AllowFilter = false;

                // Set the column edit to be the repository
                ParticipantDeviceColumnNameColumn.ColumnEdit = mobileStatusRepository;
                SetColumnSortMode(ParticipantDeviceColumnNameColumn);
            }
        }

        protected override bool IsColumnNeedToolTip(string columnName)
        {

            if (columnName == columnsDetails.ConvertToAlias(DEVICE_TYPE_ID))
                return true;

            return base.IsColumnNeedToolTip(columnName);
        }

        private void HandleExpirationDateColumns()
        {
            HandleExpirationDateColumn(DataEntities.VOICE_EXPIRATION_DATE_COLUMN);
            HandleExpirationDateColumn(DataEntities.SCREEN_EXPIRATION_DATE_COLUMN);
            HandleExpirationDateColumn(DataEntities.LAST_EXTENDED_DATE_COLUMN);
            HandleExpirationDateColumn(DataEntities.TEXT_ARCHIVE_EXPIRATION_DAYS_COLUMN);
        }

        private void HandleChatDurationColumn()
        {
            string strChatAvgResponseTimeColumnName = columnsDetails.ConvertToAliasAndReplaceComma(CHAT_AVEREGE_RESPONSE_TIME_COLUMN);
            GridColumn chatAvgResponseTimeColumn = GridView.Columns.ColumnByFieldName(strChatAvgResponseTimeColumnName);
            string strChatMaxResponseTimeColumnName = columnsDetails.ConvertToAliasAndReplaceComma(CHAT_MAX_RESPONSE_TIME_COLUMN);
            GridColumn chatMaxResponseTimeColumnName = GridView.Columns.ColumnByFieldName(strChatMaxResponseTimeColumnName);

            if (chatAvgResponseTimeColumn != null || chatMaxResponseTimeColumnName != null)
            {
                DurationCustomRepository columnReposit = new DurationCustomRepository();
                columnReposit.BorderStyle = BorderStyles.NoBorder;
                columnReposit.AllowFocused = false;
                columnReposit.ReadOnly = true;

                if (chatAvgResponseTimeColumn != null)
                {
                    // Remove the filter option
                    chatAvgResponseTimeColumn.OptionsFilter.AllowFilter = false;
                    chatAvgResponseTimeColumn.ColumnEdit = columnReposit;
                    SetColumnSortMode(chatAvgResponseTimeColumn);
                }

                if (chatMaxResponseTimeColumnName != null)
                {
                    // Remove the filter option
                    chatMaxResponseTimeColumnName.OptionsFilter.AllowFilter = false;
                    chatMaxResponseTimeColumnName.ColumnEdit = columnReposit;
                    SetColumnSortMode(chatMaxResponseTimeColumnName);
                }
            }

        }
        private void HandleExpirationDateColumn(string columnName)
        {
            string strColumnName = columnsDetails.ConvertToAliasAndReplaceComma(columnName);
            GridColumn column = GridView.Columns.ColumnByFieldName(strColumnName);

            //set the column to show only the date in short format
            if (column != null)
            {
                column.DisplayFormat.FormatString = "d";
            }
        }

        protected override BaseQueryChart GetQueryChart()
        {
            return interactionChart;
        }

        protected override void CheckLicenseForOperationButtons()
        {
            bool HideCoaching = false;
            bool HideClip = false;
            bool HidePlay = false;
            bool HidePreview = false;
            // Analyze On Demand
            if ((!InteractionQueryContainer.WordSpottingFeatures && !InteractionQueryContainer.PhoneticsFeatures && !InteractionQueryContainer.EmotionAnalysisFeatures && !InteractionQueryContainer.TalkAnalysisFeatures) ||
                (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.AnalyzeOnDemand)) || (!DoesDBConfigured(ResourceType.ContentDb)))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.AnalyzeOnDemand.ToString()));
            }

            // Evaluation- all buttons
            if (!InteractionQueryContainer.EvaluationFeatures || (!DoesDBConfigured(ResourceType.ClsDb)))
                HideButtons(licenseButtons.GetValues(ApplicationsLicenseFeatures.NBA_Evaluation.ToString()));

            //Evaluate customers
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.EvaluateCustomerExperience))
            {
                ArrayList ToHide = new ArrayList();
                ToHide.Add(btnEvaluateCustomer);
                ToHide.Add(menuItemEvaluateCustomer);
                HideButtons(ToHide);
            }

            //Evaluate Agent
            if (!InteractionQueryContainer.HavePrivilegeToEvaluateAgent)
            {
                ArrayList ToHide = new ArrayList();
                ToHide.Add(btnEvaluateAgent);
                ToHide.Add(menuItemEvaluateAgent);
                HideButtons(ToHide);
            }

            //Calibrate
            if (!InteractionQueryContainer.HavePrivilegeToCalibrate)
            {
                ArrayList ToHide = new ArrayList();
                ToHide.Add(btnCalibrate);
                ToHide.Add(menuItemCalibrate);
                HideButtons(ToHide);
                ToHide = new ArrayList();
                ToHide.Add(btnOpenEvaluation);
                ToHide.Add(menuItemOpenEvaluation);
                HideButtons(ToHide);
            }
            // Coaching
            if (!CheckLicensingFeatures(ApplicationsLicenseFeatures.NBA_Coaching) ||
                !InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.CreatePackages) || (!DoesDBConfigured(ResourceType.QADB)))
            {
                HideButtons(licenseButtons.GetValues(ApplicationsLicenseFeatures.NBA_Coaching.ToString()));
                HideCoaching = true;
                m_bNeedToShowNpmButton = false;
            }
            // Clips
            if (!CheckLicensingFeatures(ApplicationsLicenseFeatures.NBA_Clips) ||
                !InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.CreateDeleteEditPublicClipRecordingsOwnedByUser) || (!DoesDBConfigured(ResourceType.QADB)))
            {
                HideButtons(licenseButtons.GetValues(ApplicationsLicenseFeatures.NBA_Clips.ToString()));
                HideClip = true;
            }

            // NIF
            if (!InteractionQueryContainer.NifFeatures ||
                !InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ViewFeedbackDetails) || (!DoesDBConfigured(ResourceType.NifDb)))
                HideButtons(licenseButtons.GetValues(ApplicationsLicenseFeatures.NBA_NIF.ToString()));

            // Retrieve
            if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.RetrieveInteractions))
                HideButtons(licenseButtons.GetValues(PlayerPrivilegeId.RetrieveInteractions.ToString()));

            //Find Audio
            if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.FindAudio))
                HideButtons(licenseButtons.GetValues(PlayerPrivilegeId.FindAudio.ToString()));

            // Save Send Email Interaction
            if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.SaveEmailInteractions))
                HideButtons(licenseButtons.GetValues(PlayerPrivilegeId.SaveEmailInteractions.ToString()));

            //set investigation task flag
            if (!InteractionQueryContainer.InvestigationPrivileges.Contains((int)InvestigationPrivilegeId.ViewApplicationResults) || !InteractionQueryContainer.TasksFeatures)
                HideButtons(licenseButtons.GetValues(InvestigationPrivilegeId.ViewApplicationResults.ToString() + strInvestigation));

            //Hide the free text search bar if there is no license or no privilege
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.InstantWordSearch) || !(InteractionQueryContainer.PhoneticsFeatures ||
                ChatInteractionsFeatures || EmailInteractionsFeatures))
                this.panelAdhoc.Hide();

            //Speech To Text
            if (!InteractionQueryContainer.SpeechToTextFeatures)
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.AnalyzeOnDemand.ToString() + strSpeechToText));

            //View Transcription
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ViewTranscription) || !InteractionQueryContainer.SpeechToTextFeatures)
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.ViewTranscription.ToString()));

            // Playback Requests
            if (!InteractionQueryContainer.WorkFlowLicense || (!InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.AutomaticallyApprove) && !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.AutomaticallyApproveByInteractionData) && !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RequiredComplianceApproval) && !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RequiredManagerApproval) && !InteractionQueryContainer.RequestPrivileges.Contains((int)RequestPrivilegeId.RequestOnBehalf)))
                HideButtons(licenseButtons.GetValues(UserPrivilegeId.RequiredManagerApproval.ToString()));

            //Play
            if (InteractionQueryContainer.WorkFlowLicense &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.Play) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RequiredComplianceApproval) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RequiredManagerApproval) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.AutomaticallyApprove) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.AutomaticallyApproveByInteractionData))
            {
                HideButtons(licenseButtons.GetValues(UserPrivilegeId.Play.ToString()));
                HidePlay = true;
                m_HidePlay = true;

                //don't allow to show fizzback if there is no privilege to play interactions
                menuItemViewFizzback.Visible = false;
                btnViewFizzback.Visible = false;
            }
            else if (!CheckFizzbackLicense())
            {
                menuItemViewFizzback.Visible = false;
                btnViewFizzback.Visible = false;
            }

            //Preview
            if (!InteractionQueryContainer.WorkFlowLicense || (!InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.PreviewXSeconds)))
            {
                HideButtons(licenseButtons.GetValues(UserPrivilegeId.PreviewXSeconds.ToString()));
                HidePreview = true;
            }

            // Extend Retention
            if ((!InteractionQueryContainer.ExtendRetentionFeatures) || !InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ExtendRetention))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.ExtendRetention.ToString()));
            }

            //Add Business Data value
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.AddBusinessData))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.AddBusinessData.ToString()));
            }

            //Mark As QM 
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.MarkAsQm))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.MarkAsQm.ToString()));
            }

            // Preferences
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.UsePreferences))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.UsePreferences.ToString()));
            }

            // Print
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.PrintResults))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.PrintResults.ToString()));
            }

            // Save
            if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.SaveResults))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.SaveResults.ToString()));
            }

            // open chain
            if (!CheckLicensingFeatures(ApplicationsLicenseFeatures.IA_First_Call_Resolution_Module) && !(CheckLicensingFeatures(ApplicationsLicenseFeatures.IA_Customer_Satisfaction_Module)))
            {
                HideButtons(licenseButtons.GetValues(ApplicationsLicenseFeatures.IA_First_Call_Resolution_Module.ToString()));
            }

            //remove extra seperators
            if (HideCoaching && HideClip)
                menuItemSeparator3.Visible = false;
            if (HidePreview && HidePlay)
                menuItemSeparator1.Visible = false;
            if ((!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.EvaluateCustomerExperience)) &&
                (!InteractionQueryContainer.HavePrivilegeToCalibrate) && (!InteractionQueryContainer.HavePrivilegeToEvaluateAgent))
            {
                menuItemSeparator2.Visible = false;
            }

            // if need to display the Open NPM Package button
            if (!m_bNeedToShowNpmButton)
            {
                //Instead of width = 0, making it invisible, so that tabbing will work in proper order
                //btnCreateNPMPackage.Width = 0;
                btnCreateNPMPackage.Visible = false;
            }

            // Litigation Hold buttons
            if (!InteractionQueryContainer.LitigationHoldFeatures) // if no license hide all buttons
            {
                // if both 'lock' and 'remove lock' privileges are missing - hide 'lock' and 'update lock' buttons
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.LockForLitigation.ToString()));
                HideButtons(licenseButtons.GetValues(UserPrivilegeId.RemoveLockFromLitigationAfterEscalation.ToString()));
            }
            else // license exists - check privileges
            {
                if (!InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.LockForLitigation))
                {
                    // if 'lock' privilege is missing hide the 'lock' button
                    HideButtons(licenseButtons.GetValues(NBAPrivilegeId.LockForLitigation.ToString()));

                    if (!InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RemoveLockFromLitigationAfterEscalation))
                    {
                        // if also the 'remove lock' privilege is missing - hide the 'update lick' button
                        HideButtons(licenseButtons.GetValues(UserPrivilegeId.RemoveLockFromLitigationAfterEscalation.ToString()));
                    }
                }
            }

            //AFA
            if (!InteractionQueryContainer.ContactCenterFraudPreventionFeatures || !InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.SendFraudPreventionAlert))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.SendFraudPreventionAlert.ToString()));
            }

            //RTA enrollment TODO: Use RTA privilege. In addition the button should be relate to the new privilege
            if (!InteractionQueryContainer.ContactCenterRTAFeatures ||  !InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ConfirmRejectEnrollmentStatus))
            {
                HideButtons(licenseButtons.GetValues(NBAPrivilegeId.ConfirmRejectEnrollmentStatus.ToString()));
            }

        }

        protected override ImageList GetGridResultsImageList()
        {
            return gridIcons;
        }

        protected override void PrintPage(object sender, PrintPageEventArgs e)
        {
            interactionChart.chartResults.Paint(e.Graphics, new Rectangle(0, 0, e.MarginBounds.Width, interactionChart.chartResults.Height), PaintFlags.Normal);
        }

        protected override ContextMenu GridResultsContextMenu
        {
            get
            {
                return this.operationsMenu;
            }
        }
        protected override ImageList GridResultsContextMenuImageList
        {
            get
            {
                return this.imageList1;
            }
        }
        protected override bool DoesOutputTypeHavePrivilege(int privID)
        {
            NBAPrivilegeId priv;
            foreach (object privilege in InteractionQueryContainer.InteractionPrivileges)
            {
                priv = (NBAPrivilegeId)privilege;
                if ((int)priv == privID)
                    return true;
            }
            return false;
        }

        protected override string GetCallIdColumn(QuerySearchMode mode)
        {
            if (m_searchMode == QuerySearchMode.CompleteCall)
                return DataEntities.CONTACT_ID_COLUMN_NAME;
            else
                return DataEntities.INTERACTION_ID_COLUMN_NAME;
        }
        protected override string GetApplicationName()
        {
            return InteractionQueryContainer.ApplicationName;
        }
        protected override string GetCallStartTimeColumn()
        {
            if (m_searchMode == QuerySearchMode.CompleteCall)
                return DataEntities.CONTACT_START_TIME;
            else
                return DataEntities.INTERACTION_START_TIME;
        }

        protected override string GetCallInitiatorIdColumn()
        {
            if (m_searchMode == QuerySearchMode.CompleteCall)
                return DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN;
            else
                return DataEntities.INITIATOR_USER_ID_COLUMN_NAME;
        }

        protected override string GetCallDurationColumn()
        {
            if (m_searchMode == QuerySearchMode.CompleteCall)
                return DataEntities.CONTACT_DURATION;
            else
                return DataEntities.INTERACTION_DURATION;
        }

        protected override int GetKnowElementsFilterID()
        {
            return (int)FilterType.InteractionKnownElements;
        }

        protected override int GetWordSpottingFilterId()
        {
            return (int)FilterType.WordSpottingInteractionFilter;
        }

        protected override int GetInvestigationFilterID()
        {
            return (int)FilterType.TaskInteractionFilter;
        }

        protected override int GetTimeFrameFilterID()
        {
            return (int)FilterType.TimeFrameInteractionFilter;
        }

        protected override int GetFreeExpressionFilterID()
        {
            return (int)FilterType.FreeExpressionInteractionFilter;
        }

        protected override Hashtable GetFlagsDescription()
        {
            return InteractionQueryContainer.GetTaskFlags();
        }

        protected override GridItemsIdExporter GetGridItemsExporter(String aliasIdColumnName, QuerySearchMode searchMode, GridItemsIdExporter.ExportMode selectionMode, BaseGridView grid, String queryName)
        {
            return new InteractionsIdsExporter(aliasIdColumnName, searchMode, selectionMode, grid, queryName);
        }

        protected override bool AllowedToPlay()
        {
            return !(InteractionQueryContainer.WorkFlowLicense &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.Play) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RequiredComplianceApproval) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.RequiredManagerApproval) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.AutomaticallyApprove) &&
                !InteractionQueryContainer.UserPrivileges.Contains((int)UserPrivilegeId.AutomaticallyApproveByInteractionData));
        }

        protected override BaseLayoutTree GetLayoutTree()
        {
            return new InteractionLayoutTree();
        }

        protected override bool SupportAddToFolder
        {
            get { return true; }
        }


        #endregion

        #region Helper methods

        #region General
        private void CallInformationFocused()
        {
            callInformationFocused = true;
        }

        protected virtual void CallInformationDblClick()
        {
            play_Click(this, new EventArgs());
        }

        private void callInformation_InteractionWasClicked()
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;
                panelInformation.AccessibleDescription = "Playing call";
                panelInformation.Focus();
                
                LongIdWithSiteAndServerAndUser[] callData = callInformation.GetCustomerEnrollmentSelectedElements();

                // Check if there is any row selected
                if (callData.Length == 0)
                {
                    return;
                }
                if (m_searchMode == QuerySearchMode.CompleteCall)
                {
                    PlayCalls(callData, QuerySearchMode.CompleteCall);
                }
                else
                {
                    PlayCalls(callData, QuerySearchMode.Segments);
                }                               
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void callInformation_SaveButtonWasClicked(DataTable customerSegments)
        {
            try
            {
                //Ask the user if he sure that he want's to do that
                if (StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Confirmation,
                    InteractionResources.ARE_YOU_SURE_ADJUST_CUSTOMER_VP,null,this,-1) == DialogResult.Yes)
                {

            //Getting Proxy
            IServiceFacadeProvider m_EnrollmentServiceProxy = TimeResolver.Instance.GetResourceProxy<IServiceFacadeProvider>(new ResolverArgs(ResourceType.AuthenticationManager));

            //Calling the Server side
            m_EnrollmentServiceProxy.AdjustCustomerVPOnMultiSite(LoginToken, customerSegments);
                    
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information,
                                            InteractionResources.ADJUST_CUSTOMER_VP_SUCCEED,null,this,-1);                    
                }
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError(InteractionResources.ERROR_CHANGE_ENROLLMENT_STATUS, exception);
                
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError,
                                        InteractionResources.ADJUST_CUSTOMER_VP_FAILED, exception, this, -1);

            }

            //Refresh enrollment tab.
            LoadCustomerEnrollments();

            ///TODO: Add Audit Trail
            //try
            //{
            //    //writing message to the audit trail.
            //    SendEnrollmentAuditTrailMessages(elementsData, AuditTrailMessageType.RejecteEnrollmentStatus);
            //}
            //catch (Exception exception)
            //{
            //    MessageWriter.WriteError("Failed in sending back to enrollment manually audit trail message. info {0}", exception);
            //    return;
            //}
        }

        private void UpdateActiveView()
        {
            //Find which  is selected and update default view
            //If default selected view is grid, select first chart.
            if (m_interactionActiveView == GRID_VIEW && interactionChart.ChartSelectedMode == SelectedMode.None)
            {
                btnInteractionGraph.Selected = true;
                m_interactionActiveView = QUANTITY_CHART_VIEW;
                interactionChart.ChartSelectedMode = SelectedMode.InteractionGraph;
            }
            else if (m_interactionActiveView == QUANTITY_CHART_VIEW || interactionChart.ChartSelectedMode == SelectedMode.InteractionGraph)
            {
                btnInteractionGraph.Selected = true;
                m_interactionActiveView = QUANTITY_CHART_VIEW;
                interactionChart.ChartSelectedMode = SelectedMode.InteractionGraph;
            }
            else if (m_interactionActiveView == TIME_CHART_VIEW || interactionChart.ChartSelectedMode == SelectedMode.TimeLineGraph)
            {
                btnTimeLineGraph.Selected = true;
                m_interactionActiveView = TIME_CHART_VIEW;
                interactionChart.ChartSelectedMode = SelectedMode.TimeLineGraph;
            }
            else if (m_interactionActiveView == DURATION__CHART_VIEW || interactionChart.ChartSelectedMode == SelectedMode.DurationGraph)
            {
                btnDurationGraph.Selected = true;
                m_interactionActiveView = DURATION__CHART_VIEW;
                interactionChart.ChartSelectedMode = SelectedMode.DurationGraph;
            }
            else if (m_interactionActiveView == SCATTER_CHART_VIEW || interactionChart.ChartSelectedMode == SelectedMode.ScatterInteractionGraph)
            {
                btnInteractionScatterGraph.Selected = true;
                m_interactionActiveView = SCATTER_CHART_VIEW;
                interactionChart.ChartSelectedMode = SelectedMode.ScatterInteractionGraph;
            }
        }

        private void GetLoginUserName()
        {
            IGeneralLayoutSystem generalLayout = QueryFacadeFactory.GetGeneralLayoutSystem(Token);

            UserInfo userInfo = generalLayout.GetUserDetails();

            m_loginUserFirstName = userInfo.first_name;
            m_loginUserLastName = userInfo.last_name;
        }

        private void CallInformationCallOperationActivate(CallOperations callOperationsType)
        {
            Application.DoEvents();
            Cursor.Current = Cursors.WaitCursor;

            callInformationFocused = true;
            switch (callOperationsType)
            {
                case CallOperations.Play:
                    PlayFromPreviewPane();
                    break;
                case CallOperations.EvaluateAgent:
                    EvaluateAgentFromPreviewPane();
                    break;
                case CallOperations.EvaluateCustomer:
                    EvaluateCustomerFromPreviewPane();
                    break;
                case CallOperations.Calibrate:
                    CalibrateFromPreviewPane();
                    break;
                case CallOperations.CreateCoaching:
                    CreateCoachingPackageFromPreviewPane();
                    break;
                case CallOperations.CreateClip:
                    CreateClipFromPreviewPane();
                    break;
                case CallOperations.ViewFeedback:
                    ViewFeedbackFromPreviewPane();
                    break;
                case CallOperations.MarkAsQM:
                    MarkAsQMFromPreviewPane();
                    break;
                case CallOperations.AnalyzeOnDemand:
                    analyze_Click(this, new EventArgs());
                    break;
                case CallOperations.SendEMail:
                    SendFromPreviewPane();
                    break;
                case CallOperations.Save:
                    SaveFromPreviewPane();
                    break;
                case CallOperations.Retrieve:
                    btnRetrieve_Click(this, new EventArgs());
                    break;
            }
        }

        protected override OutputType GetCurrentOutputType()
        {
            return OutputType.Interaction;
        }

        protected override BaseQueryParameters GetQueryParameters()
        {
            string strSiteID = SITE_ID_COLUMN_NAME;
            string strServerID = SEVER_ID_COLUMN_NAME;
            string strCallID;
            if (m_searchMode == QuerySearchMode.CompleteCall)
            {
                strCallID = columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.CONTACT_ID_COLUMN_NAME);
            }
            else
            {
                strCallID = columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.INTERACTION_ID_COLUMN_NAME);
            }
            return new BaseQueryParameters(InteractionQueryContainer.ApplicationName, OutputType.Interaction, m_searchMode,
                                                strSiteID, strServerID, strCallID);
        }


        #endregion

        #region Grid

        protected LongIdWithSiteAndServerAndUser[] GetSelectedElementsWithUser()
        {
            //Prepare elements array
            ArrayList elements = new ArrayList(GridView.SelectedRowsCount);
            ArrayList indexes = new ArrayList();

            // Check if there is any rows
            if (elements.Capacity > 0)
            {
                foreach (int i in GridView.GetSelectedRows())
                    indexes.Add(i);

                indexes.Sort(0, indexes.Count, null);

                for (int j = 0; j < indexes.Count; j++)
                {
                    int i = (int)indexes[j];
                    // Check for valid row
                    if (GridView.IsGroupRow(i)) continue;

                    int siteId = Convert.ToInt32(GridView.GetDataRow(i)[SITE_ID_COLUMN_NAME]);
                    int serverId = Convert.ToInt32(GridView.GetDataRow(i)[SEVER_ID_COLUMN_NAME]);
                    long callId;
                    int userId;

                    try
                    {
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                        {
                            callId = Convert.ToInt64(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.CONTACT_ID_COLUMN_NAME)]);
                            userId = Convert.ToInt32(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN)]);
                            m_contactStartTime = Convert.ToDateTime(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(CONTACT_START_TIME_COLUMN_NAME)]);
                        }
                        else
                        {
                            callId = Convert.ToInt64(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.INTERACTION_ID_COLUMN_NAME)]);
                            userId = Convert.ToInt32(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.INITIATOR_USER_ID_COLUMN_NAME)]);
                            m_contactStartTime = Convert.ToDateTime(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(INTERACTION_CONTACT_START_TIME_COLUMN_NAME)]);
                        }
                    }
                    catch (Exception e)
                    {
                        HandleException(e, m_queryParameters.ApplicationName, BaseResources.GetString("NO_PRIVILEGE_FOR_SPECIFIC_COLUMN"), ErrorTypePicture.Error);
                        throw new QueryPrivilegeException("", QueryPrivilegeException.ErrorCodes.NoPrivilegeForColumn);
                    }

                    elements.Add(new LongIdWithSiteAndServerAndUser(siteId, serverId, callId, userId));
                }
            }

            if (elements.Count == 0)
                return new LongIdWithSiteAndServerAndUser[0];
            else
                return (LongIdWithSiteAndServerAndUser[])elements.ToArray(Type.GetTypeArray(elements.ToArray())[0]);
        }

            protected LongIdWithSiteAndServerAndUser[] GetSelectedVideoElementsWithUser()
        {
            //Prepare elements array
            ArrayList elements = new ArrayList(GridView.SelectedRowsCount);
            ArrayList indexes = new ArrayList();

            // Check if there is any rows
            if (elements.Capacity > 0)
            {

                foreach (int i in GridView.GetSelectedRows())
                    indexes.Add(i);
                indexes.Sort(0, indexes.Count, null);

                for (int j = 0; j < indexes.Count; j++)
                {
                    int i = (int)indexes[j];
                    // Check for valid row
                    if (GridView.IsGroupRow(i)) continue;
                   
                    bool isMediaType = (Convert.ToInt32((GridView.GetDataRow(i))[TYPE_COLUMN_NAME]) & VIDEO_MEDIA_TYPE_ID) > 0;
                    if (!isMediaType) continue;
                    
                    int siteId = Convert.ToInt32(GridView.GetDataRow(i)[SITE_ID_COLUMN_NAME]);
                    int serverId = Convert.ToInt32(GridView.GetDataRow(i)[SEVER_ID_COLUMN_NAME]);
                    long callId;
                    int userId;

                    try
                    {
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                        {
                            callId = Convert.ToInt64(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.CONTACT_ID_COLUMN_NAME)]);
                            userId = Convert.ToInt32(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN)]);
                            m_contactStartTime = Convert.ToDateTime(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(CONTACT_START_TIME_COLUMN_NAME)]);
                        }
                        else
                        {
                            callId = Convert.ToInt64(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.INTERACTION_ID_COLUMN_NAME)]);
                            userId = Convert.ToInt32(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.INITIATOR_USER_ID_COLUMN_NAME)]);
                            m_contactStartTime = Convert.ToDateTime(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(INTERACTION_CONTACT_START_TIME_COLUMN_NAME)]);
                        }
                    }
                    catch (Exception e)
                    {
                        HandleException(e, m_queryParameters.ApplicationName, BaseResources.GetString("NO_PRIVILEGE_FOR_SPECIFIC_COLUMN"), ErrorTypePicture.Error);
                        throw new QueryPrivilegeException("", QueryPrivilegeException.ErrorCodes.NoPrivilegeForColumn);
                    }

                    elements.Add(new LongIdWithSiteAndServerAndUser(siteId, serverId, callId, userId));
                }
            }

            if (elements.Count == 0)
                return new LongIdWithSiteAndServerAndUser[0];
            else
                return (LongIdWithSiteAndServerAndUser[])elements.ToArray(Type.GetTypeArray(elements.ToArray())[0]);
        }
        private LongIdWithSiteAndServer[] GetAllElements()
        {
            //Prepare elements array
            LongIdWithSiteAndServer[] elementsData = new LongIdWithSiteAndServer[GridView.RowCount];
            int callIndex = 0;
            int siteId;
            int serverId;
            long callId;

            for (int i = 0; i < GridView.RowCount; i++)
            {
                try
                {
                    siteId = Convert.ToInt32(GridView.GetDataRow(i)[SITE_ID_COLUMN_NAME]);
                    serverId = Convert.ToInt32(GridView.GetDataRow(i)[SEVER_ID_COLUMN_NAME]);

                    if (m_searchMode == QuerySearchMode.CompleteCall)
                        callId = Convert.ToInt64(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.CONTACT_ID_COLUMN_NAME)]);
                    else
                        callId = Convert.ToInt64(GridView.GetDataRow(i)[columnsDetails.ConvertToAliasAndReplaceComma(DataEntities.INTERACTION_ID_COLUMN_NAME)]);
                }
                catch (Exception)
                {
                    throw new QueryPrivilegeException("", QueryPrivilegeException.ErrorCodes.NoPrivilegeForColumn);
                }

                elementsData[callIndex++] = new LongIdWithSiteAndServer(siteId, serverId, callId);
            }

            return elementsData;
        }

        private LongIdWithSiteAndServerAndUserAndTime[] GetSelectedElementsWithUserAndTime()
        {
            //Prepare elements array
            ArrayList elements = new ArrayList(GridView.SelectedRowsCount);
            ArrayList indexes = new ArrayList();

            // Check if there is any rows
            if (elements.Capacity > 0)
            {
                foreach (int i in GridView.GetSelectedRows())
                    indexes.Add(i);

                indexes.Sort(0, indexes.Count, null);

                for (int j = 0; j < indexes.Count; j++)
                {
                    int i = (int)indexes[j];
                    // Check for valid row
                    if (GridView.IsGroupRow(i)) continue;

                    int siteId = Convert.ToInt32(GridView.GetDataRow(i)[SITE_ID_COLUMN_NAME]);
                    int serverId = Convert.ToInt32(GridView.GetDataRow(i)[SEVER_ID_COLUMN_NAME]);
                    DateTime startTime;
                    long callId;
                    int userId;

                    try
                    {
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                        {
                            callId = Convert.ToInt64(GridView.GetDataRow(i)[ReplaceCommaInColumnName(columnsDetails.ConvertToAlias(DataEntities.CONTACT_ID_COLUMN_NAME))]);
                            userId = Convert.ToInt32(GridView.GetDataRow(i)[ReplaceCommaInColumnName(columnsDetails.ConvertToAlias(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN))]);
                            startTime = Convert.ToDateTime(GridView.GetDataRow(i)[ReplaceCommaInColumnName(columnsDetails.ConvertToAlias(DataEntities.CONTACT_START_TIME))]);
                        }
                        else
                        {
                            callId = Convert.ToInt64(GridView.GetDataRow(i)[ReplaceCommaInColumnName(columnsDetails.ConvertToAlias(DataEntities.INTERACTION_ID_COLUMN_NAME))]);
                            userId = Convert.ToInt32(GridView.GetDataRow(i)[ReplaceCommaInColumnName(columnsDetails.ConvertToAlias(DataEntities.INITIATOR_USER_ID_COLUMN_NAME))]);
                            startTime = Convert.ToDateTime(GridView.GetDataRow(i)[ReplaceCommaInColumnName(columnsDetails.ConvertToAlias(DataEntities.INTERACTION_START_TIME))]);
                        }
                    }
                    catch (Exception e)
                    {
                        HandleException(e, m_queryParameters.ApplicationName, BaseResources.GetString("NO_PRIVILEGE_FOR_SPECIFIC_COLUMN"), ErrorTypePicture.Error, this);
                        throw new QueryPrivilegeException("", QueryPrivilegeException.ErrorCodes.NoPrivilegeForColumn);
                    }

                    elements.Add(new LongIdWithSiteAndServerAndUserAndTime(siteId, serverId, callId, userId, startTime));
                }
            }
            if (elements.Count == 0)
                return new LongIdWithSiteAndServerAndUserAndTime[0];
            else
                return (LongIdWithSiteAndServerAndUserAndTime[])elements.ToArray(Type.GetTypeArray(elements.ToArray())[0]);
        }

        private bool isSelectedElementVerbatim()
        {
            int[] selectedRows = GridView.GetSelectedRows();

            if (selectedRows != null && selectedRows.Length > 0 &&
                Convert.ToInt32((GridView.GetDataRow((int)(selectedRows[0])))[TYPE_COLUMN_NAME]) == VERBATIM_MEDIA_TYPE_ID)
            {
                return true;
            }
            return false;
        }

        private bool doesSelectedElementsIncludeEmailWebOrChatOrSms()
        {
            if (!SharedInteractionResults.ChatInteractionsFeatures &&
                !SharedInteractionResults.EmailInteractionsFeatures &&
                !SharedInteractionResults.WebInteractionsFeatures && !SharedInteractionResults.SMSInteractionsFeatures)
            {
                return false;
            }

            ArrayList types = new ArrayList();
            types.Add(CHAT_MEDIA_TYPE_ID);
            types.Add(EMAIL_MEDIA_TYPE_ID);
            types.Add(WEB_MEDIA_TYPE_ID);
            types.Add(SMS_MEDIA_TYPE_ID);
            return doesSelectedElementsIncludeMediaTypes(types);
        }

        protected override bool doesSelectedElementsIncludeWeb()
        {
            if (!SharedInteractionResults.WebInteractionsFeatures)
                return false;

            ArrayList types = new ArrayList();
            types.Add(WEB_MEDIA_TYPE_ID);
            return doesSelectedElementsIncludeMediaTypes(types);
        }

        private bool doesSelectedElementsIncludeVoiceOrScreen()
        {
            ArrayList types = new ArrayList();
            types.Add(VOICE_MEDIA_TYPE_ID);
            types.Add(SCREEN_MEDIA_TYPE_ID);
            types.Add(BOTH_MEDIA_TYPE_ID);
            types.Add(UNKNOWN_MEDIA_TYPE_ID);
            return doesSelectedElementsIncludeMediaTypes(types);
        }

        private bool doesSelectedElementsIncludeVideo()
        {
            ArrayList types = new ArrayList();
            types.Add(VIDEO_MEDIA_TYPE_ID);
            return doesSelectedElementsIncludeMediaTypes(types);
        }

        private bool doesSelectedElementsIncludeMediaTypes(ArrayList types)
        {
            int[] selectedRows = GridView.GetSelectedRows();

            if (selectedRows != null && selectedRows.Length > 0)
            {
                foreach (int i in selectedRows)
                {
                    foreach (int type in types)
                    {
                        //Check if the row conatin the flag of the Media Type ID
                        bool isMediaType = (Convert.ToInt32((GridView.GetDataRow(i))[TYPE_COLUMN_NAME]) & type) > 0;
                        if (isMediaType)
                            return true;
                    }
                }
                return false;
            }
            else
                return false;

        }

        

        #region Chart selected elements check
        private bool doesSelectedChartElementsIncludeEmailWebOrChatOrSms()
        {
            if (!SharedInteractionResults.ChatInteractionsFeatures &&
                !SharedInteractionResults.EmailInteractionsFeatures &&
                !SharedInteractionResults.WebInteractionsFeatures &&
                !SharedInteractionResults.SMSInteractionsFeatures)
                return false;

            ArrayList types = new ArrayList();
            types.Add(CHAT_MEDIA_TYPE_ID);
            types.Add(EMAIL_MEDIA_TYPE_ID);
            types.Add(WEB_MEDIA_TYPE_ID);
            types.Add(SMS_MEDIA_TYPE_ID);

            return doesSelectedChartElementsIncludeMediaTypes(types);
        }

        private bool doesSelectedChartElementsIncludeWeb()
        {
            if (!SharedInteractionResults.WebInteractionsFeatures)
                return false;

            ArrayList types = new ArrayList();
            types.Add(WEB_MEDIA_TYPE_ID);
            return doesSelectedChartElementsIncludeMediaTypes(types);
        }

        private bool doesSelectedChartElementsIncludeVoiceOrScreen()
        {
            ArrayList types = new ArrayList();
            types.Add(VOICE_MEDIA_TYPE_ID);
            types.Add(SCREEN_MEDIA_TYPE_ID);
            types.Add(BOTH_MEDIA_TYPE_ID);
            types.Add(UNKNOWN_MEDIA_TYPE_ID);
            return doesSelectedChartElementsIncludeMediaTypes(types);
        }

        private bool doesSelectedChartElementsIncludeMediaTypes(ArrayList types)
        {
            if (interactionChart.SelectedSeries == -1 && interactionChart.SelectedPoint == -1)
                return false;
            //Find the selected point
            if (interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == null
                || interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == "")
                return false;
            //find details according to point tag
            string pointTag = interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint];
            string splitter = ";";
            string[] tags = pointTag.Split(splitter.ToCharArray());
            int mediaType = Convert.ToInt32(tags[9]);
            foreach (int type in types)
            {
                if (mediaType == type)
                    return true;
            }
            return false;
        }
        #endregion

        #endregion // Grid

        #region Chart
        private void PlayChartItem()
        {
            this.btnPlayChart_Click(null, null);
        }
        protected void PopulateChart()
        {
            if (btnInteractionGraph.Selected == true)
                PopulateInteractionGraph();
            else if (btnTimeLineGraph.Selected == true)
                PopulateTimeLineGraph();
            else if (btnDurationGraph.Selected == true)
                PopulateDurationGraph();
            else if (btnInteractionScatterGraph.Selected == true)
                PopulateInteractionScatterGraph();
        }

        private void PopulateInteractionGraph()
        {
            ArrayList colorArray = new ArrayList();
            if (m_queryChartResults == null || m_queryChartResults.Tables.Count == 0)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                m_excitementPoint.Clear();
                int maxLocation = 0;


                DataRow[] rows = null;
                string strSort;
                //Find number of users in dataset
                if (m_searchMode == QuerySearchMode.Segments)
                {
                    strSort = columnsDetails.ConvertToAlias(DataEntities.FORMATTED_NAME_COLUMN_NAME) + ", " + columnsDetails.ConvertToAlias(DataEntities.INITIATOR_USER_ID_COLUMN_NAME);
                    rows = m_queryChartResults.Tables[0].Select(" ", strSort);
                    lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_SEGMENTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                    lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " " + InteractionQueryContainer.InteractionResources.GetString("INTERACTION_GRAPH");
                }
                else if (m_searchMode == QuerySearchMode.CompleteCall)
                {
                    strSort = columnsDetails.ConvertToAlias(DataEntities.FORMATTED_NAME_COLUMN_NAME) + ", " + columnsDetails.ConvertToAlias(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN);
                    rows = m_queryChartResults.Tables[0].Select(" ", strSort);
                    lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_CONTACTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                    lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " - " + InteractionQueryContainer.InteractionResources.GetString("CONTACTS_GRAPH");
                }

                //calculate number of different agents
                int initiatorUserId = -1;
                int agentCount = 0;
                int numberOfCallsPerAgent = 0;
                int maxNumberOfCallsPerAgent = 0;
                foreach (DataRow row in rows)
                {
                    int newInitiatorUserId = -1;
                    try
                    {
                        newInitiatorUserId = Convert.ToInt32(row[INITIATOR_USER_ID_COLUMN]);
                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }

                    if (initiatorUserId != newInitiatorUserId)
                    {
                        numberOfCallsPerAgent = 1;
                        agentCount++;
                    }
                    else
                    {
                        numberOfCallsPerAgent++;
                    }

                    InsertIntoColorArray(colorArray, row, numberOfCallsPerAgent - 1);

                    initiatorUserId = newInitiatorUserId;
                    if (numberOfCallsPerAgent > maxNumberOfCallsPerAgent)
                    {
                        maxNumberOfCallsPerAgent = numberOfCallsPerAgent;
                    }
                }
                // clear prev data
                interactionChart.chartResults.ClearData(ClearDataFlag.AllData);
                interactionChart.chartResults.OpenData(COD.IniValues, /**/maxNumberOfCallsPerAgent /*rows.GetLength(0) */, agentCount + 1);
                interactionChart.chartResults.OpenData(COD.Values,/**/maxNumberOfCallsPerAgent /*rows.GetLength(0)*/, agentCount);

                initiatorUserId = -1;
                int rowNum = -1;
                int locationInRow = 0;//Location on Axis X
                //set the most popular color in a series as the series default color
                for (int i = 0; i < interactionChart.chartResults.NSeries; i++)
                    interactionChart.chartResults.Series[i].Color = interactionChart.GetSeriesColor((Hashtable)colorArray[i]);


                //Initialize the tolltip array
                string[,] tooltipArray = new string[maxNumberOfCallsPerAgent + 1, agentCount];

                //this string is to prepare space for picture in post paint.
                string demoString = "11";
                int score;
                foreach (DataRow row in rows)
                {

                    int newInitiatorUserId = Convert.ToInt32(row[INITIATOR_USER_ID_COLUMN]);
                    if (initiatorUserId != newInitiatorUserId)
                    {
                        rowNum++;
                        initiatorUserId = newInitiatorUserId;
                        try
                        {
                            if (row.IsNull(FORMATTED_NAME_COLUMN))
                                Name = initiatorUserId.ToString() + demoString;
                            else
                                Name = row[FORMATTED_NAME_COLUMN] + demoString;
                        }
                        catch (Exception)
                        {
                            HandlePrivilegeError();
                            return;
                        }
                        interactionChart.chartResults.AxisX.Label[rowNum] = Name;
                        locationInRow = 0;
                    }

                    try
                    {
                        score = CalculateSystemScore(row);
                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }

                    if (interactionChart.CheckRowIsValid(score))
                    {
                        string rowDetails;
                        //Save information for later use as playback
                        try
                        {
                            string callDuration = (row[INTERACTION_DURATION_COLUMN]).ToString();
                            if (callDuration == "") //for email interactions
                                callDuration = "0";
                            TimeSpan duration = new TimeSpan(Convert.ToInt64(callDuration));
                            rowDetails = row[SITE_ID_COLUMN] + ";" + row[SERVER_ID_COLUMN] + ";" + row[INTERACTION_ID_COLUMN] + ";" + row[INTERACTION_START_TIME_COLUMN] + ";" + duration.ToString() + ";" + row[FIRST_NAME_COLUMN] + ";" + row[LAST_NAME_COLUMN] + ";" + row[INITIATOR_USER_ID_COLUMN] + ";" + row[FORMATTED_NAME_COLUMN] + ";" + row[TYPE_COLUMN_NUMBER];
                        }
                        catch (Exception)
                        {
                            HandlePrivilegeError();
                            return;
                        }
                        interactionChart.chartResults.IniValue[locationInRow, rowNum] = locationInRow;
                        interactionChart.chartResults.Value[locationInRow, rowNum] = locationInRow + 0.6;
                        Color pointColor = interactionChart.GetChartItemColor(score);
                        //if the points color is different then the series color thatn change the color
                        if (pointColor != interactionChart.GetSeriesColor((Hashtable)colorArray[locationInRow]))
                            interactionChart.chartResults.Point[locationInRow, rowNum].Color = pointColor;
                        //insert the row details into the tooltip array
                        tooltipArray[locationInRow, rowNum] = rowDetails;

                        //Find if there is excitement to the row, and if do save the point to draw the icon				
                        CalculateExcitement(row, locationInRow, rowNum);

                        locationInRow++;
                        if (maxLocation < locationInRow)
                            maxLocation = locationInRow;
                    }


                }
                interactionChart.ToolTipArray = tooltipArray;
                interactionChart.chartResults.CloseData(COD.Values);
                interactionChart.chartResults.CloseData(COD.IniValues);
                DesignInteractionChart(rowNum, maxLocation);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void PopulateTimeLineGraph()
        {
            ArrayList colorArray = new ArrayList();

            if (m_queryChartResults == null || m_queryChartResults.Tables.Count == 0)
                return;
            this.Cursor = Cursors.WaitCursor;

            int maxLocation = 0;

            m_excitementPoint.Clear();

            //Initialize chart header
            lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " " + InteractionQueryContainer.InteractionResources.GetString("TIME_LINE_GRAPH");


            DataRow[] rows = null;
            string strSort;
            //Find number of users in dataset
            if (m_searchMode == QuerySearchMode.Segments)
            {
                strSort = columnsDetails.ConvertToAlias(DataEntities.FORMATTED_NAME_COLUMN_NAME) + ", " + columnsDetails.ConvertToAlias(DataEntities.INITIATOR_USER_ID_COLUMN_NAME);
                rows = m_queryChartResults.Tables[0].Select(" ", strSort);
                lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_SEGMENTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " " + InteractionQueryContainer.InteractionResources.GetString("INTERACTION_GRAPH");
            }
            else if (m_searchMode == QuerySearchMode.CompleteCall)
            {
                strSort = columnsDetails.ConvertToAlias(DataEntities.FORMATTED_NAME_COLUMN_NAME) + ", " + columnsDetails.ConvertToAlias(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN);
                rows = m_queryChartResults.Tables[0].Select(" ", strSort);
                lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_CONTACTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " - " + InteractionQueryContainer.InteractionResources.GetString("CONTACTS_GRAPH");
            }

            //calculate number of different agents
            int initiatorUserId = -1;
            int agentCount = 0;

            DateTime minStartTime = DateTime.MaxValue;
            DateTime startTime = DateTime.MaxValue;
            TimeSpan startTimeDelta = new TimeSpan(0);
            int numberOfCallsPerAgent = 0;
            int maxNumberOfCallsPerAgent = 0;
            foreach (DataRow row in rows)
            {
                try
                {
                    int newInitiatorUserId = Convert.ToInt32(row[INITIATOR_USER_ID_COLUMN]);
                    if (initiatorUserId != newInitiatorUserId)
                    {
                        numberOfCallsPerAgent = 1;
                        agentCount++;
                    }
                    else
                    {
                        numberOfCallsPerAgent++;
                    }
                    initiatorUserId = newInitiatorUserId;
                    if ((DateTime)row[INTERACTION_START_TIME_COLUMN] < minStartTime)
                    {
                        minStartTime = (DateTime)row[INTERACTION_START_TIME_COLUMN];
                    }
                }
                catch (Exception)
                {
                    HandlePrivilegeError();
                    return;
                }
                InsertIntoColorArray(colorArray, row, numberOfCallsPerAgent - 1);
                if (numberOfCallsPerAgent > maxNumberOfCallsPerAgent)
                {
                    maxNumberOfCallsPerAgent = numberOfCallsPerAgent;
                }
            }
            //Create round min start time for display
            minStartTime = minStartTime.AddMinutes(-minStartTime.Minute);
            minStartTime = minStartTime.AddSeconds(-minStartTime.Second);
            minStartTime = minStartTime.AddMilliseconds(-minStartTime.Millisecond);
            TimeSpan minStartHour = new TimeSpan(minStartTime.Day, minStartTime.Hour, minStartTime.Minute, minStartTime.Second);

            // clear prev data
            interactionChart.chartResults.ClearData(ClearDataFlag.AllData);
            interactionChart.chartResults.CloseData(COD.IniValues);
            interactionChart.chartResults.OpenData(COD.IniValues, maxNumberOfCallsPerAgent /*rows.GetLength(0)/**/ , agentCount + 1);
            interactionChart.chartResults.OpenData(COD.Values, maxNumberOfCallsPerAgent /*rows.GetLength(0)/**/, agentCount);

            //set the most popular color in a series as the series default color
            for (int i = 0; i < interactionChart.chartResults.NSeries; i++)
            {
                interactionChart.chartResults.Series[i].Color = interactionChart.GetSeriesColor((Hashtable)colorArray[i]);
                interactionChart.chartResults.Series[i].BorderColor = Color.White;
                interactionChart.chartResults.Series[i].Border = true;
                interactionChart.chartResults.Series[i].BorderEffect = BorderEffect.None;
            }

            //Initialize the tolltip array
            string[,] tooltipArray = new string[maxNumberOfCallsPerAgent + 1, agentCount];

            initiatorUserId = -1;
            int rowNum = -1;
            int locationInRow = 0;//Location on Axis X
            int indx = 0;
            //this string is to prepare space for picture in post paint.
            string demoString = "11";
            int score = 0;
            foreach (DataRow row in rows)
            {
                int newInitiatorUserId;
                indx++;
                try
                {
                    newInitiatorUserId = Convert.ToInt32(row[INITIATOR_USER_ID_COLUMN]);
                }
                catch (Exception)
                {
                    HandlePrivilegeError();
                    return;
                }
                if (initiatorUserId != newInitiatorUserId)
                {
                    rowNum++;
                    initiatorUserId = newInitiatorUserId;
                    try
                    {
                        if (row.IsNull(FORMATTED_NAME_COLUMN))
                            Name = initiatorUserId.ToString() + demoString;
                        else
                            Name = row[FORMATTED_NAME_COLUMN] + demoString;
                        interactionChart.chartResults.AxisX.Label[rowNum] = Name;

                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }
                    indx = 0;

                }

                try
                {
                    score = CalculateSystemScore(row);
                }
                catch (Exception)
                {
                    HandlePrivilegeError();
                    return;
                }

                if (interactionChart.CheckRowIsValid(score))
                {
                    string callDuration;
                    string rowDetails;
                    TimeSpan duration;
                    //Save information for later use as playback
                    try
                    {
                        startTime = (DateTime)row[INTERACTION_START_TIME_COLUMN];
                        startTimeDelta = startTime.Subtract(minStartTime);
                        //Calculating inital place in row
                        locationInRow = Convert.ToInt32(startTimeDelta.TotalSeconds);
                        callDuration = (row[INTERACTION_DURATION_COLUMN]).ToString();
                        if (callDuration == "") //for email interactions
                            callDuration = "0";
                        duration = new TimeSpan(Convert.ToInt64(callDuration));
                        rowDetails = row[SITE_ID_COLUMN] + ";" + row[SERVER_ID_COLUMN] + ";" + row[INTERACTION_ID_COLUMN] + ";" + row[INTERACTION_START_TIME_COLUMN] + ";" + duration.ToString() + ";" + row[FIRST_NAME_COLUMN] + ";" + row[LAST_NAME_COLUMN] + ";" + row[INITIATOR_USER_ID_COLUMN] + ";" + row[FORMATTED_NAME_COLUMN] + ";" + row[TYPE_COLUMN_NUMBER];
                        interactionChart.chartResults.IniValue[indx, rowNum] = locationInRow + minStartHour.TotalSeconds;
                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }
                    interactionChart.chartResults.Value[indx, rowNum] = locationInRow + minStartHour.TotalSeconds + Convert.ToInt32(duration.TotalSeconds);

                    Color pointColor = interactionChart.GetChartItemColor(score);
                    //if the points color is different then the series color thatn change the color
                    if (pointColor != interactionChart.GetSeriesColor((Hashtable)colorArray[indx]))
                        interactionChart.chartResults.Point[indx, rowNum].Color = pointColor;
                    tooltipArray[indx, rowNum] = rowDetails;

                    //Find if there is excitement to the row, and if do save the point to draw the icon
                    int locationInBox = locationInRow + (int)minStartHour.TotalSeconds + (Convert.ToInt32(duration.TotalSeconds) / 2 - 10);
                    CalculateExcitement(row, locationInBox, rowNum);

                    if (maxLocation < locationInRow)
                        maxLocation = locationInRow;
                }
            }
            interactionChart.ToolTipArray = tooltipArray;
            interactionChart.chartResults.CloseData(COD.Values);
            interactionChart.chartResults.CloseData(COD.IniValues);
            DesignTimeLineChart(rowNum, maxLocation, minStartHour.TotalSeconds);

            Cursor = Cursors.Default;

        }

        private void PopulateDurationGraph()
        {
            ArrayList colorArray = new ArrayList();
            if (m_queryChartResults == null || m_queryChartResults.Tables.Count == 0)
                return;
            Cursor = Cursors.WaitCursor;
            int maxLocation = 0;
            m_excitementPoint.Clear();
            //Initialize chart header
            lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " " + InteractionQueryContainer.InteractionResources.GetString("DURATION_GRAPH");

            DataRow[] rows = null;
            string strSort;
            //Find number of users in dataset
            if (m_searchMode == QuerySearchMode.Segments)
            {
                strSort = columnsDetails.ConvertToAlias(DataEntities.FORMATTED_NAME_COLUMN_NAME) + ", " + columnsDetails.ConvertToAlias(DataEntities.INITIATOR_USER_ID_COLUMN_NAME);
                rows = m_queryChartResults.Tables[0].Select(" ", strSort);
                lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_SEGMENTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " " + InteractionQueryContainer.InteractionResources.GetString("INTERACTION_GRAPH");
            }
            else if (m_searchMode == QuerySearchMode.CompleteCall)
            {
                strSort = columnsDetails.ConvertToAlias(DataEntities.FORMATTED_NAME_COLUMN_NAME) + ", " + columnsDetails.ConvertToAlias(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN);
                rows = m_queryChartResults.Tables[0].Select(" ", strSort);
                lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_CONTACTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " - " + InteractionQueryContainer.InteractionResources.GetString("CONTACTS_GRAPH");
            }

            //calculate number of different agents
            int initiatorUserId = -1;
            int agentCount = 0;
            int numberOfCallsPerAgent = 0;
            int maxNumberOfCallsPerAgent = 0;
            foreach (DataRow row in rows)
            {
                int newInitiatorUserId;
                try
                {
                    newInitiatorUserId = Convert.ToInt32(row[INITIATOR_USER_ID_COLUMN]);
                }
                catch (Exception)
                {
                    HandlePrivilegeError();
                    return;
                }
                if (initiatorUserId != newInitiatorUserId)
                {
                    numberOfCallsPerAgent = 1;
                    agentCount++;
                }
                else
                {
                    numberOfCallsPerAgent++;
                }

                InsertIntoColorArray(colorArray, row, numberOfCallsPerAgent - 1);

                initiatorUserId = newInitiatorUserId;
                if (numberOfCallsPerAgent > maxNumberOfCallsPerAgent)
                {
                    maxNumberOfCallsPerAgent = numberOfCallsPerAgent;
                }
            }

            // clear prev data
            interactionChart.chartResults.ClearData(ClearDataFlag.AllData);
            interactionChart.chartResults.CloseData(COD.IniValues);
            interactionChart.chartResults.OpenData(COD.IniValues, maxNumberOfCallsPerAgent /*rows.GetLength(0)*/ , agentCount + 1);
            interactionChart.chartResults.OpenData(COD.Values, maxNumberOfCallsPerAgent /*rows.GetLength(0)*/, agentCount);

            for (int i = 0; i < interactionChart.chartResults.NSeries; i++)
            {
                interactionChart.chartResults.Series[i].Color = interactionChart.GetSeriesColor((Hashtable)colorArray[i]);
                interactionChart.chartResults.Series[i].BorderColor = Color.White;
                interactionChart.chartResults.Series[i].Border = true;
                interactionChart.chartResults.Series[i].BorderEffect = BorderEffect.None;
            }

            //Initialize the tolltip array
            string[,] tooltipArray = new string[maxNumberOfCallsPerAgent + 1, agentCount];

            initiatorUserId = -1;
            int rowNum = -1;
            int locationInRow = 0;//Location on Axis X
            int indx = 0;
            //this string is to prepare space for picture in post paint.
            string demoString = "11";
            int score = 0;
            foreach (DataRow row in rows)
            {
                indx++;
                int newInitiatorUserId = Convert.ToInt32(row[INITIATOR_USER_ID_COLUMN]);
                if (initiatorUserId != newInitiatorUserId)
                {
                    rowNum++;
                    initiatorUserId = newInitiatorUserId;
                    try
                    {
                        if (row.IsNull(FORMATTED_NAME_COLUMN))
                            Name = initiatorUserId.ToString() + demoString;
                        else
                            Name = row[FORMATTED_NAME_COLUMN] + demoString;
                        interactionChart.chartResults.AxisX.Label[rowNum] = Name;
                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }
                    locationInRow = 0;
                    indx = 0;
                }

                try
                {
                    score = CalculateSystemScore(row);
                }
                catch (Exception)
                {
                    HandlePrivilegeError();
                    return;
                }

                if (interactionChart.CheckRowIsValid(score))
                {
                    string rowDetails;
                    string callDuration;
                    TimeSpan duration;
                    //Save information for later use as playback
                    try
                    {
                        callDuration = (row[INTERACTION_DURATION_COLUMN]).ToString();
                        if (callDuration == "") //for email interactions
                            callDuration = "0";
                        duration = new TimeSpan(Convert.ToInt64(callDuration));
                        rowDetails = row[SITE_ID_COLUMN] + ";" + row[SERVER_ID_COLUMN] + ";" + row[INTERACTION_ID_COLUMN] + ";" + row[INTERACTION_START_TIME_COLUMN] + ";" + duration.ToString() + ";" + row[FIRST_NAME_COLUMN] + ";" + row[LAST_NAME_COLUMN] + ";" + row[INITIATOR_USER_ID_COLUMN] + ";" + row[FORMATTED_NAME_COLUMN] + ";" + row[TYPE_COLUMN_NUMBER];
                        interactionChart.chartResults.IniValue[indx, rowNum] = locationInRow;

                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }
                    interactionChart.chartResults.Value[indx, rowNum] = locationInRow + Convert.ToInt32(duration.TotalSeconds);

                    Color pointColor = interactionChart.GetChartItemColor(score);
                    //if the points color is different then the series color thatn change the color
                    if (pointColor != interactionChart.GetSeriesColor((Hashtable)colorArray[indx]))
                        interactionChart.chartResults.Point[indx, rowNum].Color = pointColor;
                    tooltipArray[indx, rowNum] = rowDetails;

                    //Find if there is excitement to the row, and if do save the point to draw the icon
                    int locationInBox = locationInRow + (Convert.ToInt32(duration.TotalSeconds) / 2 - 10);
                    CalculateExcitement(row, locationInBox, rowNum);

                    locationInRow = locationInRow + Convert.ToInt32(duration.TotalSeconds);
                    if (maxLocation < locationInRow)
                        maxLocation = locationInRow;
                }
            }
            interactionChart.ToolTipArray = tooltipArray;
            interactionChart.chartResults.CloseData(COD.Values);
            interactionChart.chartResults.CloseData(COD.IniValues);
            DesignDurationChart(rowNum, maxLocation, DateTime.Now);
            Cursor = Cursors.Default;
        }

        private void PopulateInteractionScatterGraph()
        {
            if (m_queryChartResults == null || m_queryChartResults.Tables.Count == 0)
                return;

            Cursor = Cursors.WaitCursor;
            m_excitementPoint.Clear();


            DataRow[] rows = null;
            //Find number of users in dataset
            if (m_searchMode == QuerySearchMode.Segments)
            {
                rows = m_queryChartResults.Tables[0].Select(" ", columnsDetails.ConvertToAlias(DataEntities.INITIATOR_USER_ID_COLUMN_NAME));
                lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_SEGMENTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " - " + InteractionQueryContainer.InteractionResources.GetString("INTERACTION_SCATTER_GRAPH");
            }
            else if (m_searchMode == QuerySearchMode.CompleteCall)
            {
                rows = m_queryChartResults.Tables[0].Select(" ", columnsDetails.ConvertToAlias(DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN));
                lblChartResults.Text = string.Format(InteractionQueryContainer.InteractionResources.GetString("DISPLAYING_CONTACTS"), m_queryChartResults.Tables[0].Rows.Count.ToString("N0"));
                lblQueryName.Text = InteractionQueryContainer.InteractionResources.GetString("QUERY") + " " + m_queryName + " - " + InteractionQueryContainer.InteractionResources.GetString("CONTACTS_SCATTER_GRAPH");
            }

            // clear prev data
            interactionChart.chartResults.ClearData(ClearDataFlag.AllData);
            interactionChart.chartResults.CloseData(COD.IniValues);
            interactionChart.chartResults.OpenData(COD.Values, 0, rows.Length);
            interactionChart.chartResults.OpenData(COD.XValues, 0, rows.Length);

            //Initialize TollTip Array
            interactionChart.ToolTipArray = new string[1, rows.Length + 1];

            int i = 1;
            int score = 0;
            foreach (DataRow row in rows)
            {

                try
                {
                    score = CalculateSystemScore(row);
                }
                catch (Exception)
                {
                    HandlePrivilegeError();
                    return;
                }
                if (interactionChart.CheckRowIsValid(score))
                {
                    string rowDetails;
                    string callDuration;
                    TimeSpan duration;
                    //Save information for later use as playback
                    try
                    {
                        callDuration = (row[INTERACTION_DURATION_COLUMN]).ToString();
                        if (callDuration == "") //for email interactions
                            callDuration = "0";
                        duration = new TimeSpan(Convert.ToInt64(callDuration));
                        rowDetails = row[SITE_ID_COLUMN] + ";" + row[SERVER_ID_COLUMN] + ";" + row[INTERACTION_ID_COLUMN] + ";" + row[INTERACTION_START_TIME_COLUMN] + ";" + duration.ToString() + ";" + row[FIRST_NAME_COLUMN] + ";" + row[LAST_NAME_COLUMN] + ";" + row[INITIATOR_USER_ID_COLUMN] + ";" + row[FORMATTED_NAME_COLUMN] + ";" + row[TYPE_COLUMN_NUMBER];
                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }
                    //Handling DBNull value.
                    try
                    {
                        if (row[QUALITY_COLUMN] is DBNull)
                            interactionChart.chartResults.Value[0, i] = 0;
                        else
                            interactionChart.chartResults.Value[0, i] = Convert.ToInt32(row[QUALITY_COLUMN]);

                        if (row[PRODUCTIVITY_COLUMN] is DBNull)
                            interactionChart.chartResults.XValue[0, i] = 0;
                        else
                            interactionChart.chartResults.XValue[0, i] = Convert.ToInt32(row[PRODUCTIVITY_COLUMN]);
                    }
                    catch (Exception)
                    {
                        HandlePrivilegeError();
                        return;
                    }

                    interactionChart.chartResults.Point[0, i].Color = interactionChart.GetChartItemColor(score);
                    interactionChart.chartResults.Point[0, i].BorderColor = Color.White;
                    interactionChart.chartResults.Point[0, i].Border = true;
                    interactionChart.ToolTipArray[0, i] = rowDetails;

                    CalculateExcitement(row, (int)interactionChart.chartResults.Value[0, i], (int)interactionChart.chartResults.XValue[0, i]);

                    i++;
                }
            }


            interactionChart.chartResults.CloseData(COD.Values);
            interactionChart.chartResults.CloseData(COD.XValues);
            DesignScatterGraph();
            Cursor = Cursors.Default;

        }


        private void DesignInteractionChart(int rowNum, int maxLocation)
        {
            interactionChart.chartResults.Gallery = Gallery.Gantt;
            interactionChart.chartResults.AxisX.Gridlines = false;
            interactionChart.chartResults.AxisY.Gridlines = false;
            interactionChart.chartResults.AxisX.Title.Text = "";
            interactionChart.chartResults.AxisY.Title.Text = "";
            interactionChart.chartResults.AxisX.TextColor = Color.FromArgb(222, 231, 239);
            interactionChart.chartResults.AxisY.TextColor = Color.FromArgb(222, 231, 239);
            interactionChart.chartResults.AxisY.Position = AxisPosition.Far;
            interactionChart.chartResults.Scrollable = false;
            interactionChart.AutoScroll = true;

            interactionChart.chartResults.AxisY.LabelsFormat.Format = AxisFormat.None;
            interactionChart.chartResults.AxisY.Min = 0;
            if (maxLocation < 25)
                interactionChart.chartResults.AxisY.Max = 25;
            else
                interactionChart.chartResults.AxisY.Max = maxLocation;
            interactionChart.chartResults.AxisY.ScaleUnit = 1;
            interactionChart.chartResults.AxisX.Min = 0;
            interactionChart.chartResults.AxisX.ScaleUnit = 1;
            //Set Graph Size
            int height = (rowNum + 1) * 22 + 90; ;
            int width = (maxLocation + 1) * 22 + 90;
            //if the width is samller than the screen width then set it to the screen width
            if (width < Math.Max(670, this.Width - 35))
                width = Math.Max(670, this.Width - 35);
            interactionChart.ChartWidth = width;
            interactionChart.ChartHeight = height;

            interactionChart.chartResults.AxisX.Step = 1;
            interactionChart.chartResults.AxisY.Step = 0;
            interactionChart.chartResults.AxisY.PixPerUnit = 20;
            interactionChart.chartResults.AxisX.PixPerUnit = 20;
            interactionChart.chartResults.Refresh();
        }

        private void DesignTimeLineChart(int rowNum, int maxLocation, double minStartHour)
        {
            interactionChart.chartResults.AxisY.LabelValue = 1.1574074074074074E-05;
            interactionChart.chartResults.Gallery = Gallery.Gantt;
            interactionChart.chartResults.AxisX.Gridlines = false;
            interactionChart.chartResults.AxisY.Gridlines = false;
            interactionChart.chartResults.AxisX.Title.Text = "";
            interactionChart.chartResults.AxisY.Title.Text = "";
            interactionChart.chartResults.AxisY.Position = AxisPosition.Far;
            interactionChart.chartResults.AxisX.TextColor = Color.FromArgb(222, 231, 239);
            interactionChart.chartResults.Scrollable = false;
            interactionChart.chartResults.AxisX.Step = 1;
            interactionChart.chartResults.AxisY.Step = 900;
            interactionChart.chartResults.AxisY.MinorStep = 300;
            interactionChart.chartResults.AxisY.Min = minStartHour;
            interactionChart.AutoScroll = true;

            int hourCount;
            //set the graph timespan for minimum 2 hours
            if (maxLocation < 7200)
            {
                interactionChart.chartResults.AxisY.Max = minStartHour + 7200;
                hourCount = (int)7200 / 3600;
            }
            else
            {
                interactionChart.chartResults.AxisY.Max = minStartHour + maxLocation + 3600;
                hourCount = (int)(maxLocation + 3600) / 3600;
            }

            interactionChart.chartResults.AxisY.ForceZero = false;
            interactionChart.chartResults.AxisY.LabelsFormat.Format = AxisFormat.Time;
            interactionChart.chartResults.AxisY.FirstLabel = 0;
            interactionChart.chartResults.AxisY.ScaleUnit = 1;
            interactionChart.chartResults.AxisY.Gridlines = true;
            interactionChart.chartResults.AxisY.Visible = true;
            interactionChart.chartResults.AxisY.LabelsFormat.Decimals = 0;
            interactionChart.chartResults.AxisY.TextColor = Color.Black;
            interactionChart.chartResults.AxisX.Min = 0;
            interactionChart.chartResults.AxisX.ScaleUnit = 1;
            //Set Graph Height and Width
            int height = (rowNum + 1) * 22 + 90;
            //each hoursis 240 pixels
            int width = (int)(hourCount) * 240 + 190;
            //if the width is samller than the screen width then set it to the screen width
            if (width < this.Width - 30)
                width = this.Width - 30;
            //if the width is bigger than Control max width (32767 pixels) then change the timespan between line (defualt 15 minutes)
            if (width > 32767)
                interactionChart.chartResults.AxisY.Step = (int)1800 * (width / 32767);

            interactionChart.ChartHeight = height;

            //The ChartFx has a limitation on the product of the hiegth and width (we have determined that the max_product will be 80,000,000)
            //In order not to pass this limitation, if (and only if) the product of the above is bigger than max_product, than the width will be 
            //calculated according to this formula: width = max_product/height
            int max_product = 80000000;
            if (height * width > max_product)
            {
                //calculate the width
                width = max_product / height;
                //change the timespan between line to 2 hours (defualt 15 minutes)
                interactionChart.chartResults.AxisY.Step = 7200;
            }

            interactionChart.ChartWidth = width;

            interactionChart.chartResults.AxisX.PixPerUnit = 20;
            interactionChart.chartResults.Refresh();
        }

        private void DesignDurationChart(int rowNum, int maxLocation, DateTime minStartTime)
        {
            interactionChart.chartResults.AxisY.LabelValue = 1.1574074074074074E-05;
            interactionChart.chartResults.Gallery = Gallery.Gantt;
            interactionChart.chartResults.AxisX.Gridlines = false;
            interactionChart.chartResults.AxisY.Gridlines = false;
            interactionChart.chartResults.AxisX.Title.Text = "";
            interactionChart.chartResults.AxisY.Title.Text = "";
            interactionChart.chartResults.AxisY.Position = AxisPosition.Far;
            interactionChart.chartResults.AxisX.TextColor = Color.FromArgb(222, 231, 239);
            interactionChart.chartResults.Scrollable = false;
            interactionChart.chartResults.AxisX.Step = 1;
            interactionChart.chartResults.AxisY.Step = 900; //300 - 5 minutes;
            interactionChart.chartResults.AxisY.MinorStep = 300; //60  - 1 minutes;
            interactionChart.chartResults.AxisY.Min = 0;
            interactionChart.AutoScroll = true;

            int hourCount;
            //set the graph timespan to minimum 2 hours
            if (maxLocation < 7200)
            {
                interactionChart.chartResults.AxisY.Max = 7200;
                hourCount = (int)7200 / 3600;
            }
            else
            {
                interactionChart.chartResults.AxisY.Max = maxLocation;
                hourCount = (int)maxLocation / 3600;
            }

            interactionChart.chartResults.AxisY.ForceZero = true;
            interactionChart.chartResults.AxisY.LabelsFormat.Format = AxisFormat.Time;
            interactionChart.chartResults.AxisY.FirstLabel = 0;
            interactionChart.chartResults.AxisY.ScaleUnit = 1;
            interactionChart.chartResults.AxisY.Gridlines = true;
            interactionChart.chartResults.AxisY.Visible = true;
            interactionChart.chartResults.AxisY.LabelsFormat.Decimals = 0;
            interactionChart.chartResults.AxisY.TextColor = Color.Black;
            interactionChart.chartResults.AxisX.Min = 0;
            interactionChart.chartResults.AxisX.ScaleUnit = 1;
            //Set Graph Height and Width
            int height = (rowNum + 1) * 22 + 90;
            //each hour is 240 pixels
            int width = (int)(hourCount) * 240 + 190;
            //if the width is samller than the screen width then set it to the screen width
            if (width < this.Width - 30)
                width = this.Width - 30;
            //if the width is bigger than Control max width (32767 pixels) then change the timespan between line (defualt 15 minutes)
            if (width > 32767)
                interactionChart.chartResults.AxisY.Step = (int)1800 * (width / 32767);

            interactionChart.ChartWidth = width;
            interactionChart.ChartHeight = height;
            interactionChart.chartResults.AxisX.PixPerUnit = 20;
            interactionChart.chartResults.Refresh();
        }

        private void DesignScatterGraph()
        {
            interactionChart.chartResults.Gallery = Gallery.Scatter;
            interactionChart.chartResults.Series[0].MarkerShape = MarkerShape.Circle;
            interactionChart.chartResults.MarkerSize = 8;
            interactionChart.chartResults.Scrollable = false;
            interactionChart.chartResults.AxisX.Title.Text = columnsDetails.ConvertToAlias(m_chartCriteriaData.RequestedColumn[PRODUCTIVITY_COLUMN]);
            interactionChart.chartResults.AxisX.Title.Font = FormUtils.AdjustFont(new Font("Verdana", 8, FontStyle.Bold));
            interactionChart.chartResults.AxisX.Title.Alignment = StringAlignment.Center;
            interactionChart.chartResults.AxisX.Min = 0;
            interactionChart.chartResults.AxisX.Max = 100;
            interactionChart.chartResults.AxisX.TextColor = Color.Black;
            interactionChart.chartResults.AxisX.Step = 10;
            interactionChart.chartResults.AxisX.Position = AxisPosition.Near;
            interactionChart.chartResults.AxisX.Gridlines = true;
            interactionChart.chartResults.AxisX.Grid.Color = Color.FromArgb(189, 186, 189);
            interactionChart.chartResults.AxisY.Title.Text = columnsDetails.ConvertToAlias(m_chartCriteriaData.RequestedColumn[QUALITY_COLUMN]);
            interactionChart.chartResults.AxisY.Title.Font = FormUtils.AdjustFont(new Font("Verdana", 8, FontStyle.Bold));
            interactionChart.chartResults.AxisY.Title.Alignment = StringAlignment.Center;
            interactionChart.chartResults.AxisY.Min = 0;
            interactionChart.chartResults.AxisY.Max = 100;
            interactionChart.chartResults.AxisY.Step = 10;
            interactionChart.chartResults.AxisY.TextColor = Color.Black;
            interactionChart.chartResults.AxisY.LabelValue = 10;
            interactionChart.chartResults.AxisY.Label[1] = "10";
            interactionChart.chartResults.AxisY.Label[2] = "20";
            interactionChart.chartResults.AxisY.Label[3] = "30";
            interactionChart.chartResults.AxisY.Label[4] = "40";
            interactionChart.chartResults.AxisY.Label[5] = "50";
            interactionChart.chartResults.AxisY.Label[6] = "60";
            interactionChart.chartResults.AxisY.Label[7] = "70";
            interactionChart.chartResults.AxisY.Label[8] = "80";
            interactionChart.chartResults.AxisY.Label[9] = "90";
            interactionChart.chartResults.AxisY.Label[10] = "100";
            interactionChart.chartResults.AxisY.Position = AxisPosition.Near;
            interactionChart.chartResults.AxisY.Gridlines = true;
            interactionChart.chartResults.AxisY.Grid.Color = Color.FromArgb(189, 186, 189);
            //interactionChart.chartResults.Height				   = Math.Min(400,interactionChart.Height);//400;
            interactionChart.AutoScroll = true;
            interactionChart.ChartHeight = this.Height - 100;
            interactionChart.ChartWidth = this.Width - 30;
            interactionChart.chartResults.Refresh();
        }

        protected override CriteriaData GetChartCriteria(QuerySearchMode searchMode)
        {
            CriteriaData criteriaData = new CriteriaData(OutputType.Interaction);
            criteriaData.SearchMode = searchMode.ToString();
            InteractionUserSettingsData data = (InteractionUserSettingsData)GetUserSettings()[OutputType.Interaction];

            if (m_queryContainer.QueryID > 0)
            {
                //use user specific query settings
                criteriaData.TopMaxResults = Convert.ToInt32(data.GetGridColumnParamaters(searchMode, m_queryContainer.QueryID, ColumnsParameters.TopMax));
                criteriaData.OrderByColumn = data.GetGridColumnParamaters(searchMode, m_queryContainer.QueryID, ColumnsParameters.SortByField);
                criteriaData.OrderByDirection = data.GetGridColumnParamaters(searchMode, m_queryContainer.QueryID, ColumnsParameters.SortOrder);
            }
            else
            {	//use default query settings
                criteriaData.TopMaxResults = Convert.ToInt32(data.GetGridColumnParamaters(searchMode, data.GetDefaultQueryId, ColumnsParameters.TopMax));
                criteriaData.OrderByColumn = timeColumns.GetTimeColumn(OutputType.Interaction, searchMode);
                //the sort order default value for complete and for segments are the same
                criteriaData.OrderByDirection = data.GetGridColumnParamaters(QuerySearchMode.Segments, data.GetDefaultQueryId, ColumnsParameters.SortOrder);
            }


            string[] chartColumns = null;
            if (searchMode == QuerySearchMode.Segments)
            {
                chartColumns = CreateColumnsArrayForInteractionChart();
            }
            else if (searchMode == QuerySearchMode.CompleteCall)
            {
                chartColumns = CreateColumnsArrayForContactChart();
            }

            criteriaData.RequestedColumn = chartColumns;

            return criteriaData;
        }

        private string[] CreateColumnsArrayForContactChart()
        {
            string[] chartColumns = new String[11];
            chartColumns[0] = DataEntities.CONTACT_ID_COLUMN_NAME;
            chartColumns[1] = DataEntities.CONTACT_START_TIME;
            chartColumns[2] = DataEntities.CONTACT_DURATION;
            chartColumns[3] = DataEntities.CONTACT_INITIATOR_USER_ID_COLUMN;
            chartColumns[4] = DataEntities.FIRST_NAME_COLUMN_NAME;
            chartColumns[5] = DataEntities.LAST_NAME_COLUMN_NAME;
            chartColumns[6] = "nice_interactions.dbo.tblReservedXX.RuleDefaultSystemScore";
            chartColumns[7] = "nice_interactions.dbo.tblReservedXX.RuleDefaultSystemEmotion";
            chartColumns[8] = DataEntities.PRODUCTIVITY_COLUMN_NAME;
            chartColumns[9] = DataEntities.QUALITY_COLUMN_NAME;
            chartColumns[10] = DataEntities.FORMATTED_NAME_COLUMN_NAME;
            return chartColumns;
        }

        private string[] CreateColumnsArrayForInteractionChart()
        {
            string[] chartColumns = new String[11];
            chartColumns[0] = DataEntities.INTERACTION_ID_COLUMN_NAME;
            chartColumns[1] = DataEntities.INTERACTION_START_TIME;
            chartColumns[2] = DataEntities.INTERACTION_DURATION;
            chartColumns[3] = DataEntities.INITIATOR_USER_ID_COLUMN_NAME;
            chartColumns[4] = DataEntities.FIRST_NAME_COLUMN_NAME;
            chartColumns[5] = DataEntities.LAST_NAME_COLUMN_NAME;
            chartColumns[6] = DataEntities.SCORE_COLUMN_NAME;
            chartColumns[7] = DataEntities.EMOTION_COLUMN_NAME;
            chartColumns[8] = DataEntities.PRODUCTIVITY_COLUMN_NAME;
            chartColumns[9] = DataEntities.QUALITY_COLUMN_NAME;
            chartColumns[10] = DataEntities.FORMATTED_NAME_COLUMN_NAME;

            return chartColumns;
        }

        private void UpdateTaskFlagAfterPlayFromChart(LongIdWithSiteAndServer selected)
        {
            //check if it filter by investigation task
            ConditionFilterCriteriaData filterCriteriaData = (ConditionFilterCriteriaData)m_criteriaData.GetFilterById((int)FilterType.TaskInteractionFilter);
            if (filterCriteriaData == null || filterCriteriaData.IsEmpty) return;

            int[] taskIds = GetTaskFlagFilterCriteria(filterCriteriaData);
            if (taskIds[0] > 0 && taskIds.Length == 1)//Only if we redirect from the IM - and it can be only one category
            {
                LongIdWithSiteAndServer[] itemsToUpdate = new LongIdWithSiteAndServer[1];
                itemsToUpdate[0] = selected;

                bool bUpdateResult = UpdatePublicFlags(itemsToUpdate, taskIds[0], InvestigationFlags.Reviewed);
                if (bUpdateResult)
                {
                    StringBuilder builder = new StringBuilder();
                    builder.Append("[" + columnsDetails.ConvertToAlias(DataEntities.INTERACTION_ID_COLUMN_NAME) + "]");
                    builder.Append(" = ");
                    builder.Append(selected.Id.ToString());
                    builder.Append(" AND ");
                    builder.Append("[" + "SiteId" + "]");
                    builder.Append(" = ");
                    builder.Append(selected.SiteId.ToString());
                    builder.Append(" AND ");
                    builder.Append("[" + columnsDetails.ConvertToAlias(TASK_FLAG_COLUMN) + "]");
                    builder.Append(" = ");
                    builder.Append(((int)InvestigationFlags.PendingReview).ToString());

                    DataRow[] rows = m_queryResults.Tables[0].Select(builder.ToString());
                    if (rows.Length > 0)
                    {
                        rows[0][columnsDetails.ConvertToAlias(TASK_FLAG_COLUMN)] = (int)InvestigationFlags.Reviewed;
                    }
                }
            }
        }


        #region Chart Calculation methods
        /// <summary>
        /// This function calculates the color according to the score.
        /// </summary>

        private void CalculateExcitement(DataRow row, int locationInRow, int rowNum)
        {
            if (!(row[EXCITEMENT_COLUMN] is DBNull))
            {
                try
                {
                    if ((int)row[EXCITEMENT_COLUMN] == 1)
                    {
                        string point = locationInRow.ToString() + ";" + rowNum.ToString();
                        m_excitementPoint.Add(point);
                    }
                }
                catch (Exception) { }
            }
            //Copy the points to chart user control.
            interactionChart.ExcitementPoint = m_excitementPoint;
        }

        private int CalculateSystemScore(DataRow row)
        {
            int systemScore;
            //Handle the case of DB Null value on the DB.
            if (row[SYSTEM_SCORE_COLUMN] is DBNull)
                systemScore = NA_SCORE;
            else
            {
                try
                {
                    systemScore = Convert.ToInt32(row[SYSTEM_SCORE_COLUMN]);
                }
                catch (Exception)
                {
                    systemScore = NA_SCORE;
                }

            }

            return systemScore;
        }

        private void HandlePrivilegeError()
        {
            lblChartResults.Text = "";
            lblQueryName.Text = "";
            string msg = BaseResources.GetString("NO_PRIVILEGE_FOR_SPECIFIC_COLUMN");
            StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InsufficientPrivileges, msg, null, this, -1);
            Cursor = Cursors.Default;
        }
        #endregion Chart calculation methods

        #endregion // Chart

        #region Call Information

        /// <summary>
        /// Method sends start & end time parameters to fulfill by ticks.
        /// </summary>
        private void GetPreviewData(out NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData.PreviewData previewData, out long startCall, out long stopCall)
        {
            // Set default value
            previewData = null;
            //startCall = stopCall = DateTime.Now;
            startCall = stopCall = 0;

            // Get the selected rows
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            if (callData.Length > 0)
            {
                // Get the query executer facade
                ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                if (m_searchMode == QuerySearchMode.CompleteCall)
                {
                    previewData = queryExecuterSystem.GetContactPreviewData(callData[0], out startCall, out stopCall, RemotingQueryTypes.AccordingToCriteria);
                }
                else if (m_searchMode == QuerySearchMode.Segments)
                {
                    previewData = queryExecuterSystem.GetInteractionPreviewData(callData[0], out startCall, out stopCall, RemotingQueryTypes.AccordingToCriteria);
                }
            }
        }

        private void OpenCallInformationPanel()
        {
            // Get the selected rows
            if (isSelectedElementVerbatim())
            {   //In case of verbatim interactions, the preview tabs are hidden
                callInformation.Hide();
                return;
            }
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            if (callData.Length == 1)
            {
                if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
                {
                    //Hiding unnecessary tabs
                    callInformation.HideButtonsForChatWebOrEmailOrSms();
                    //Sets the focused tab
                    callInformation.SetSelectedModeForChatWebOrEmailOrSms();

                    //Sets tab header next to the comment tab
                    if (doesSelectedElementsIncludeMediaTypes(new ArrayList() { CHAT_MEDIA_TYPE_ID }))
                    {
                        callInformation.SetSTTButtonText(QueryClientCommonDataEntities.CommonResources.GetString("CHAT"));
                    }
                    else if (doesSelectedElementsIncludeMediaTypes(new ArrayList() { SMS_MEDIA_TYPE_ID }))
                    {
                        callInformation.SetSTTButtonText(QueryClientCommonDataEntities.CommonResources.GetString("SMS"));
                    }

                    else
                    {
                        callInformation.SetSTTButtonText(QueryClientCommonDataEntities.CommonResources.GetString("EMAIL"));
                    }
                }
                else //voice/scrren
                {
                    if (SharedInteractionResults.ChatInteractionsFeatures || SharedInteractionResults.EmailInteractionsFeatures)
                    {
                        callInformation.ShowButtonsForVoiceOrScreen();
                        callInformation.SetSTTButtonText(QueryClientCommonDataEntities.CommonResources.GetString("TRANSCRIPTION"));
                        callInformation.SetSelectedModeForVoiceOrScreen();
                    }
                }
            }

            if (initializeCommentPrivilege == false)
            {
                try
                {
                    GetLoginUserName();
                }
                catch (Exception e)
                {
                    HandleException(e);
                    return;
                }

                //Check privileges for comments
                m_privilegeForComment = InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.AddModifyDeleteComment) ? true : false;
                m_privilegeForOthersComment = InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ModifyDeleteOthersComment) ? true : false;
                callInformation.InitializeCommentsPrivileges(m_privilegeForComment, m_privilegeForOthersComment);

                initializeCommentPrivilege = true;
            }

            if (callData.Length == 1)
            {
                LongIdWithSiteAndServerAndUser[] selected = GetSelectedElementsWithUser();
                callInformation.InteractionsIDs = selected[0];
                if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
                {
                    callInformation.textInteractionMode = true;
                    if (doesSelectedElementsIncludeWeb())
                        callInformation.TextInteractionType = InteractionType.Web;
                    else
                        callInformation.TextInteractionType = InteractionType.Chat_And_EMail;
                }
                else
                {
                    callInformation.textInteractionMode = false;
                }
                int[] tasks = ExtractTaskID();
                if (tasks[0] > 0)
                {
                    callInformation.OpenPanel(callData[0], m_searchMode, tasks);
                }
                else if (FreeTextWordsIDs != null)
                {
                    string formula = GetSearchTextFormula();
                    callInformation.OpenPanel(callData[0], m_searchMode, formula);
                }
                else
                {
                    callInformation.OpenPanel(callData[0], m_searchMode);
                }
            }
        }

        private void SaveCommentsToDB()
        {
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }
            PrivilegeResults priv = PrivilegeResults.AllHavePrivilege;
            if (callData.Length > 0)
            {
                CallItemsData commentsData = callInformation.GetComments();
                ICommonInteractionEntityOperationsSystem entityOperationsSystem = null;
                try
                {
                    // Get the entities operations facade
                    entityOperationsSystem = (ICommonInteractionEntityOperationsSystem)QueryFacadeFactory.GetEntityOperationSystem(Token, OutputType.Interaction);
                }
                catch (Exception e)
                {
                    HandleException(e);
                    return;
                }

                //Add check that update is on the correct id (interaction or contact id).
                if (m_searchMode == QuerySearchMode.CompleteCall && Convert.ToInt64(commentsData.tblItemXX.Rows[0][1]) == callData[0].Id)
                {
                    entityOperationsSystem.UpdateContactCallItems(commentsData, callData[0], out priv, m_contactStartTime);
                }
                else if (m_searchMode == QuerySearchMode.Segments && Convert.ToInt64(commentsData.tblItemXX.Rows[0][0]) == callData[0].Id)
                {
                    entityOperationsSystem.UpdateInteractionCallItems(commentsData, callData[0], out priv, m_contactStartTime);
                }

            }

            if (priv == PrivilegeResults.NoneHavePrivilege)
            {
                string msg = BaseResources.GetString("NO_PRIVILEGE_TO_UPDATE_COMMENT");
                string[] suggestedActions = { BaseResources.GetString("CONTACT_YOUR_SA") };
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InsufficientPrivileges, msg, suggestedActions, null, null, this, -1);
            }
            else
                LoadComments();
        }


        private void LoadComments()
        {
            // Get the selected rows
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            try
            {
                ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                CallItemsData comments = new CallItemsData();
                int maxSequenceNumber = 0;
                // Check if there is any row selected
                if (callData.Length > 0)
                {
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                        queryExecuterSystem.GetContactCallItems(callData[0], CallItemType.Comments, out comments, out maxSequenceNumber);
                    else if (m_searchMode == QuerySearchMode.Segments)
                        queryExecuterSystem.GetInteractionCallItems(callData[0], CallItemType.Comments, out comments, out maxSequenceNumber);

                    callInformation.LoadComments(comments, LoginUser, BaseSmartCacheUtils.GetUserFormattedName(LoginUser), m_contactStartTime);
                }
                else
                    return;
            }
            catch (Exception e)
            {
                HandleException(e);
                return;
            }
        }

        private void LoadCategoriesPreviewData()
        {
            LongIdWithSiteAndServer[] callData;
            try{
                callData = GetLongSelectedElements();
                if (callData.Length == 0)
                {
                    return;
                }
            }
            catch (QueryPrivilegeException){
                return;
            }
            try
            {
                ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                CategoriesPreviewData categoriesData = queryExecuterSystem.GetCategoriesPreviewData(callData, m_searchMode);
                callInformation.UpdateCategoriesData(categoriesData);
            }
            catch (Exception e)
            {
                HandleException(e);
                return;
            }
        }
        private void LoadParticipantsFromDB()
        {
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }
            NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData.ExtendedCallData participants = new NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData.ExtendedCallData();
            if (callData.Length > 0)
            {
                try
                {
                    LongIdWithSiteAndServer[] id = new LongIdWithSiteAndServer[1];
                    id[0] = new LongIdWithSiteAndServer(callData[0].SiteId, callData[0].ServerId, callData[0].Id);
                    ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        //Call the API GetContactExtendedCallData in the query server with the value Login Token of the user in order to get only the data 
                        //he have privilege on
                        participants = queryExecuterSystem.GetContactExtendedCallData(id, LoginToken, RemotingQueryTypes.AccordingToCriteria);
                    }
                    else if (m_searchMode == QuerySearchMode.Segments)
                    {
                        //Call the API GetInteractionExtendedCallData in the query server with the value Login Token of the user in order to get only the data 
                        //he have privilege on
                        participants = queryExecuterSystem.GetInteractionExtendedCallData(id, LoginToken, RemotingQueryTypes.AccordingToCriteria);

                    }

                    this.callInformation.UpdateParticipantData(participants);
                }
                catch (Exception e)
                {
                    HandleException(e);
                    return;
                }
            }
        }

        private void LoadInteractions()
        {
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            if (callData.Length > 0)
            {
                string msg;

                try
                {
                    DataSet interactions = null;
                    DataSet contacts = null;

                    InteractionUserSettingsData data = (InteractionUserSettingsData)(GetUserSettings()[CurrentOutputType]);
                    //the default top max value is the same for segments and for complete
                    int topMax = Convert.ToInt32(data.GetGridColumnParamaters(QuerySearchMode.Segments, data.GetDefaultQueryId, ColumnsParameters.TopMax));


                    LongIdWithSiteAndServer[] id = new LongIdWithSiteAndServer[1];
                    id[0] = new LongIdWithSiteAndServer(callData[0].SiteId, callData[0].ServerId, callData[0].Id);
                    ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);

                    string[] interactionRequestedColumn = data.GetGridColumns(QuerySearchMode.Segments, data.GetDefaultQueryId);

                    string[] contactRequestedColumn = data.GetGridColumns(QuerySearchMode.CompleteCall, data.GetDefaultQueryId);

                    if (m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        msg = InteractionQueryContainer.InteractionResources.GetString("FAILED_TO_GET_SEGMENTS");
                        interactions = queryExecuterSystem.GetInteractionsOfContacts(interactionRequestedColumn, id, topMax, RemotingQueryTypes.AccordingToCriteria);
                        if (interactions != null && interactions.Tables["Table"] != null)
                        {
                            callInformation.LoadInteractionData(interactions);
                        }
                    }
                    else if (m_searchMode == QuerySearchMode.Segments)
                    {
                        msg = InteractionQueryContainer.InteractionResources.GetString("FAILED_TO_GET_COMPLETECALL");
                        contacts = queryExecuterSystem.GetContactsOfInteractions(contactRequestedColumn, id, topMax, RemotingQueryTypes.AccordingToCriteria);
                        if (contacts != null && contacts.Tables["Table"] != null)
                        {
                            callInformation.LoadContactData(contacts);
                        }
                    }
                }
                catch (Exception we)
                {
                    HandleException(we);
                    return;
                }

            }
        }

        private void LoadRecordings()
        {
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }
            NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData.ExtendedCallData recordings = new NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData.ExtendedCallData();
            if (callData.Length > 0)
            {
                try
                {
                    LongIdWithSiteAndServer[] id = new LongIdWithSiteAndServer[1];
                    id[0] = new LongIdWithSiteAndServer(callData[0].SiteId, callData[0].ServerId, callData[0].Id);
                    ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        recordings = queryExecuterSystem.GetContactExtendedCallData(id, RemotingQueryTypes.AccordingToCriteria);
                    }
                    else if (m_searchMode == QuerySearchMode.Segments)
                    {
                        recordings = queryExecuterSystem.GetInteractionExtendedCallData(id, RemotingQueryTypes.AccordingToCriteria);
                    }

                    this.callInformation.UpdateRecordingData(recordings);
                }
                catch (Exception e)
                {
                    HandleException(e);
                    return;
                }
            }
        }

        private void LoadPreviewData()
        {
            LongIdWithSiteAndServer[] callData;
            NiceApplications.UnifiedQuery.SharedQueryCommon.SharedData.PreviewData previewData = null;
            long startCall = 0, stopCall = 0;

            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            if (callData.Length == 0)
            {
                callInformation.ClearPreviewData();
                return;
            }

            try
            {
                // Get data for the current call
                GetPreviewData(out previewData, out startCall, out stopCall);
            }
            catch (WebException we)
            {
                HandleException(we);
                return;
            }
            catch (Exception ex)
            {
                HandleException(ex, m_queryParameters.ApplicationName, InteractionQueryContainer.InteractionResources.GetString("CANT_SHOW_PREVIEW_DATA"), ErrorTypePicture.Error);
            }

            try
            {
                DateTime strCall = new DateTime(startCall).ToLocalTime();
                DateTime stpCall = new DateTime(stopCall).ToLocalTime();

                // Update the data in the preview control
                callInformation.UpdatePreviewData(previewData, strCall, stpCall);
            }
            catch (Exception ex)
            {
                HandleException(ex, m_queryParameters.ApplicationName, InteractionQueryContainer.InteractionResources.GetString("CANT_SHOW_PREVIEW_DATA"), ErrorTypePicture.Error);
                return;
            }

            OpenCallInformationPanel();
        }

        private void LoadWeb()
        {
            LongIdWithSiteAndServer[] callData;

            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            if (callData.Length == 0)
                return;

            try
            {
                ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                WebInteractionObjectHierarchy[] webObjectHierarchy = queryExecuterSystem.GetWebInteractionFullData(callData, RemotingQueryTypes.AccordingToCriteria, m_searchMode);
                this.callInformation.UpdateWebData(webObjectHierarchy);
            }
            catch (Exception ex)
            {
                HandleException(ex);
                return;
            }
        }

        private void LoadWords()
        {
            LongIdWithSiteAndServer[] callData;
            int[] iTaskId;
            FilterCriteriaData filter;

            // Get the selected rows
            // Get TaskID 
            // Load Word Spotting Filter
            try
            {
                iTaskId = ExtractTaskID();
                callData = GetLongSelectedElements();
                filter = this.m_criteriaData.GetFilterById((int)FilterType.WordSpottingInteractionFilter);
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            try
            {
                ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                DataTable wordsTable = new DataTable();
                DataTable wordsTableCertainty = new DataTable();

                // Check if there is any row selected
                if (callData.Length > 0)
                {
                    ArrayList groupsID = new ArrayList();
                    ArrayList wordsID = new ArrayList();
                    ArrayList groupsWords = new ArrayList();
                    TimeSpan satisfyingFilterTime = new TimeSpan();
                    if (CAFilterData != null)
                    {
                        GetCAWordsAndGroups(out groupsID, out wordsID);
                    }
                    if (filter != null)
                    {
                        if (m_freeTextWordsIDs != null && !filter.IsEmpty && filter.WordComplexFilterData.FreeTextIncluded)
                        {
                            ReplaceFreeTextWithIDs(filter);
                        }
                        foreach (int taskID in iTaskId)
                        {
                            queryExecuterSystem.GetCallWordsData(taskID, callData[0], filter.Filter.OuterXml,
                                                                 out wordsTable, groupsID, out groupsWords, out satisfyingFilterTime, m_searchMode);
                            if (wordsTable.Rows.Count > 0)
                                break;
                        }
                    }
                    else
                    {
                        foreach (int taskID in iTaskId)
                        {

                            queryExecuterSystem.GetCallWordsData(taskID, callData[0], null, out wordsTable, groupsID,
                                                                 out groupsWords, out satisfyingFilterTime, m_searchMode);
                            if (wordsTable.Rows.Count > 0)
                                break;
                        }
                    }
                    ArrayList wordsIds = InsertWordsGroupToWordsArray(groupsWords, wordsID);

                    FilterCriteriaData interactionKnownElements = this.m_criteriaData.GetFilterById((int)FilterType.InteractionKnownElements);
                    // if the criteria from MY
                    if (interactionKnownElements != null)
                    {
                        //mark all relevant words from all tasks
                        if (wordsTable.Columns.Contains(BRELEVANT_DATA_COLUMN_NAME))
                        {
                            foreach (DataRow row in wordsTable.Rows)
                            {
                                if (wordsIds.Contains(row[WORD_DATA_COLUMN_NAME]))
                                    row[BRELEVANT_DATA_COLUMN_NAME] = "True";
                            }

                        }
                    }
                    callInformation.UpdateWordsGrid(wordsTable, wordsIds, satisfyingFilterTime);

                }
                else
                    return;
            }
            catch (Exception e)
            {
                HandleException(e);
                return;
            }

            OpenCallInformationPanel();
        }

        private void LoadSpeakers()
        {
            LongIdWithSiteAndServer[] callData;
            int[] iTaskId;
            Hashtable speakersTable;

            try
            {

                // Get the selected rows
                callData = GetLongSelectedElements();
                // Get TaskID - relevant for redirect from IM
                iTaskId = ExtractTaskID();

                ICommonInteractionQueryExceuterSystem queryExecuterSystem
                    = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);

                if (iTaskId.Length > 0)
                {
                    //Insight manager redirect is always from a single category
                    speakersTable = queryExecuterSystem.GetRelevantSpeakersOfCategory(iTaskId[0]);
                }
                else
                {
                    speakersTable = new Hashtable();
                }


                // Get Speaker results
                DataSet speakerResults = GetSpeakersResults(callData);

                if (speakerResults != null && speakerResults.Tables.Count > 0)
                {
                    callInformation.UpdateSpeakersGrid(speakerResults.Tables[0], speakersTable);
                }

            }
            catch (Exception e)
            {
                HandleException(e);
                return;
            }
            OpenCallInformationPanel();
        }

        private DataSet GetSpeakersResults(LongIdWithSiteAndServer[] interactions)
        {
            DataSet queryResults;

            //create criteria
            var criteria = new CriteriaData(OutputType.Interaction)
            {
                SearchMode = QuerySearchMode.Segments.ToString(),
                TopMaxResults = 1500,
                //This columns are part of the data we need to present in the speaker preview
                RequestedColumn = new[]
                                            {
                                                AFA_FRAUDSTER_ID, 
                                                AFA_VOICE_PRINT_TAG,
                                                AFA_FRAUDSTER_SCORE
                                            }
            };
            criteria.AddCriteriaTag();

            FilterCriteriaData knownElementsFilter =
                FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.KnownElementsType,
                                                                (int)FilterType.InteractionKnownElements);
            knownElementsFilter.KnownElementsFilterData.LongKnownElementsList = interactions;            

            criteria.UpdateFilter(knownElementsFilter);

            try
            {
                IQueryExecuterSystem queryExecuterSystem = GetQueryExecuterSystem();
                queryResults = queryExecuterSystem.RunCriteria(criteria.InnerXml, RemotingQueryTypes.AccordingToCriteria);
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError("Error occured while trying to get information from selected rows. info:{0}", exception);
                queryResults = null;
            }
            return queryResults;
        }

        private void LoadCustomerEnrollments()
        {
            LongIdWithSiteAndServer[] callData;

            try
            {
                // Get the selected rows
                callData = GetLongSelectedElements();               

                // Get enrollment results
                DataTable speakerResults = GetCustomerEnrollmentsResults(callData);

                if (speakerResults != null)
                {
                    callInformation.UpdateCustomerEnrollmentGrid(speakerResults);
                }
            }
            catch (Exception e)
            {
                HandleException(e);
                return;
            }
        }

        private DataTable GetCustomerEnrollmentsResults(LongIdWithSiteAndServer[] interactions)
        {
            DataTable result = new DataTable();

            try
            {
                IServiceFacadeProvider enrollmentServiceProxy = TimeResolver.Instance.GetResourceProxy
                    <IServiceFacadeProvider>
                    (new ResolverArgs(ResourceType.AuthenticationManager));

                result = enrollmentServiceProxy.GetCustomerInteractionsResultsOnMultiSite(WorkAreaBase.LoginToken, interactions[0]);
            }
            catch (Exception ex)
            {
                MessageWriter.WriteError("Failed to load customer's enrollment results", ex);
            }

            return result;
        }

        private void LoadExceptions()
        {
            LongIdWithSiteAndServer[] callData;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }
            DataSet exceptions = new DataSet();
            if (callData.Length > 0)
            {
                try
                {
                    ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        queryExecuterSystem.GetContacExceptionData(callData[0], out exceptions);
                    }
                    else if (m_searchMode == QuerySearchMode.Segments)
                    {
                        queryExecuterSystem.GetInteractionExceptionData(callData[0], out  exceptions);
                    }

                    this.callInformation.UpdateExceptionGrid(exceptions);
                }
                catch (Exception e)
                {
                    HandleException(e);
                    return;
                }
            }
        }

        private void ReplaceFreeTextWithIDs(FilterCriteriaData filter)
        {
            WordsComplexFilterCriteriaData wordsFilterData = filter.WordComplexFilterData;
            DataTable wordIdTable = wordsFilterData.ElementsConditionData;
            string wordsFormula = wordsFilterData.Formula;

            foreach (DataRow word in wordIdTable.Rows)
            {
                DataRow[] freeTextRows = m_freeTextWordsIDs.Select("nvcText = '" + word["nvcText"] + "'");
                if (freeTextRows.Length > 0)
                {
                    DataRow row = freeTextRows[0];
                    wordsFormula = wordsFormula.Replace("{" + Convert.ToString(word["iID"]) + ",2}", "{" + Convert.ToString(row["iID"]) + ",0}");
                }
            }

            filter.WordComplexFilterData.Formula = wordsFormula;
            filter.WordComplexFilterData.ElementsConditionData = m_freeTextWordsIDs.Copy();
            filter.WordComplexFilterData.ElementsConditionData.AcceptChanges();
        }

        protected int[] ExtractTaskID()
        {
            int[] iTaskID = { -1 };
            if (m_criteriaData == null)
                return iTaskID;
            //Get the investigation task filter - call the investigator and ge a CAFilterData with the words
            FilterCriteriaData investigationFilter = this.m_criteriaData.GetFilterById((int)FilterType.TaskInteractionFilter);
            if (investigationFilter != null)
            {
                //get the investigation id and type				
                ConditionFilterCriteriaData certaintyData = (ConditionFilterCriteriaData)investigationFilter;
                // If there is category filter but the user checked the 'un-categorized' checkbox
                // Means the results is not contains task-ids
                if (certaintyData != null)
                {
                    iTaskID = GetTaskFlagFilterCriteria(certaintyData);
                }
            }
            return iTaskID;
        }

        private void GetCAWordsAndGroups(out ArrayList groupsID, out ArrayList wordsID)
        {
            groupsID = new ArrayList();
            wordsID = new ArrayList();

            foreach (BaseCAFilterData.tblFilterRow row in CAFilterData.tblFilter)
            {
                if (row.iType == (int)enumCAFilterTypes.WORD)
                {
                    wordsID.Add(row.iID);
                }
                else
                {
                    groupsID.Add(row.iID);
                }
            }
        }

        private ArrayList InsertWordsGroupToWordsArray(ArrayList groupsWords, ArrayList wordsID)
        {
            int iwordID;
            foreach (object wordId in groupsWords)
            {
                iwordID = (int)wordId;
                if (!wordsID.Contains(iwordID))
                {
                    wordsID.Add(iwordID);
                }
            }
            return wordsID;
        }

        private void callInformation_UpdateSelectedRow()
        {
            // Get the selected rows
            LongIdWithSiteAndServer[] callData = null;
            try
            {
                callData = GetLongSelectedElements();
            }
            catch (Exception)
            {
                callInformation.UpdateEntity(new LongIdWithSiteAndServer(0, 0, 0));
                return;
            }

            if (callData.Length > 0)
                callInformation.UpdateEntity(callData[0]);
            else
                callInformation.UpdateEntity(new LongIdWithSiteAndServer(0, 0, 0));
        }

        #endregion // Call Information


        private void InsertIntoColorArray(ArrayList colorArray, DataRow row, int index)
        {
            int score = CalculateSystemScore(row);
            Color pointColor = interactionChart.GetChartItemColor(score);
            if (index >= colorArray.Count)
            {
                Hashtable colorTable = new Hashtable();
                colorTable.Add(pointColor, 1);
                colorArray.Add(colorTable);
            }
            else
            {
                if (((Hashtable)colorArray[index]).Contains(pointColor))
                    ((Hashtable)colorArray[index])[pointColor] = (int)((Hashtable)colorArray[index])[pointColor] + 1;
                else
                    ((Hashtable)colorArray[index]).Add(pointColor, 1);
            }
        }


        #endregion // Helper methods

        #region Preview
        private void previewTimer_Tick(object sender, EventArgs e)
        {

            // Stop the preview timer
            previewTimer.Stop();
            OpenCallInformationPanel();

        }

        #endregion // Preview Panel

        #region Event handling

        protected override void results_MouseMove(object sender, MouseEventArgs e)
        {
            this.OnResultsMouseMove(e);
        }

        protected override void gridView_ColumnFilterChanged(object sender, System.EventArgs e)
        {
            this.OnGridViewColumnFilterChanged();
        }

        protected void gridView_ShowCustomFilterDialog(object sender, CustomFilterDialogEventArgs e)
        {
            base.gridview_ShowCustomFilterDialog(sender, e);
        }

        protected override void menuItemDeleteSavedItems_Click(object sender, EventArgs e)
        {
            this.OnMenuItemDeleteSavedItemsClick();
        }

        //Create transcription button click
        protected void sttAnalyze_Click(object sender, System.EventArgs e)
        {
            Application.DoEvents();
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
                this.OnSTTAnalyzeClick();
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        protected void sttOpenTextViewer_Click(object sender, System.EventArgs e)
        {
            Application.DoEvents();
            this.OnSTTOpenTextViewerClick();
        }

        protected void btnBusinessData_Click(object sender, System.EventArgs e)
        {
            Application.DoEvents();
            this.OnButtonBusinessDataClick();
        }

        protected void analyze_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
                OnAnalyzeClick();
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        private void DCATrain_Click(object sender, EventArgs e)
        {
            TrainCallsDCA();
        }

        #region Keyboard
        private void segResults_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                OnKeyUpOrDownPressed();

        }

        override protected void OnKeyUpOrDownPressed()
        {
            int currentRow = GridView.FocusedRowHandle;

            // Set preview timer
            InteractionUserSettingsData data = (InteractionUserSettingsData)GetUserSettings()[OutputType.Interaction];
            if (data.InteractionOpenDelay >= 0)
            {
                if ((rowForExtendedInfo != currentRow) && (!GridView.IsGroupRow(currentRow)))
                {
                    // Set the timer interval
                    previewTimer.Interval = (data.InteractionOpenDelay * 1000);

                    // Set new row for preview
                    rowForExtendedInfo = currentRow;

                    // Restart the timer
                    previewTimer.Stop();
                    previewTimer.Start();
                }
            }
        }
        #endregion // Keyboard

        #region Mouse Event

        protected override void results_MouseUp(object sender, MouseEventArgs e)
        {
            ManagedResultsMouseUp(e);
            callInformationFocused = false;

            // Set preview timer
            if (((InteractionUserSettingsData)GetUserSettings()[OutputType.Interaction]).InteractionOpenDelay >= 0)
            {
                if (hitInfo.InRow || hitInfo.InRowCell)
                {
                    if (rowForExtendedInfo != hitInfo.RowHandle)
                    {
                        // Set the timer interval
                        previewTimer.Interval = (((InteractionUserSettingsData)GetUserSettings()[OutputType.Interaction]).InteractionOpenDelay * 1000);

                        // Set new row for preview
                        rowForExtendedInfo = hitInfo.RowHandle;

                        // Restart the timer
                        previewTimer.Stop();
                        previewTimer.Start();
                    }
                }
            }
        }

        private void segResults_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
        {
            if (e.EscapePressed)
                e.Action = DragAction.Cancel;

        }
        private void segResults_MouseDown(object sender, MouseEventArgs e)
        {
            doResultsMouseDownEvent(e);
        }
        private void segResults_DoubleClick(object sender, EventArgs e)
        {
            // Call to the default operation only if valid row is selected
            if (hitInfo.RowHandle >= 0)
                OnDefaultOperation(sender, e);
        }

        private void menuItemPreview_Click(object sender, EventArgs e)
        {
            if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
            }
            else //Selected Elements Include Voice Or Screen
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if play from preview succeeded the return
                        // else plat the selected interaction from the main grid
                        if (PlayFromPreviewPane())
                            return;
                    }

                    // Get the selected rows
                    LongIdWithSiteAndServerAndUser[] callData;

                    try
                    {
                        callData = GetSelectedElementsWithUser();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }
                    // Check if there is any row selected
                    if (callData.Length == 0)
                        return;

                    PreviewCalls(callData, m_searchMode);
                    UpdateTaskFlagAfterPlayFromGrid();
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void menuItemRequestPB_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
            {
                m_interactionActiveView.ToString();
                try
                {
                    Application.DoEvents();
                    this.Cursor = Cursors.WaitCursor;
                    LongIdWithSiteAndServerAndUserAndTime[] interactions;
                    if (m_interactionActiveView == GRID_VIEW)
                    {
                        interactions = GetSelectedElementsWithUserAndTime();
                    }
                    else
                    {
                        //interactions = (queryChart as InteractionChart).SelectedInteractionsWithTime;
                        interactions = null;
                    }

                    if (interactions.Length > MAX_INTERACTIONS_PER_REQUEST)
                    {
                        string msg = InteractionQueryContainer.InteractionResources.GetString("MAX_INTERACTIONS_ERROR");
                        string[] suggested = { InteractionQueryContainer.InteractionResources.GetString("MAX_INTERACTIONS_ERROR_SUG") };
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggested, null, null,
                                                this, -1);
                        return;
                    }
                    if (interactions != null && interactions.Length > 0)
                    {
                        RequestWizard wizard;
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                        {
                            wizard = new RequestWizard(PBOFacadeFactory, interactions, Token, InteractionQueryContainer.RequestPrivileges, GetLoginUser(), OutputType.Contact);
                        }
                        else
                        {
                            wizard = new RequestWizard(PBOFacadeFactory, interactions, Token, InteractionQueryContainer.RequestPrivileges, GetLoginUser(), OutputType.Interaction);
                        }
                        try
                        {
                            if (wizard.Init())
                            {

                                if (wizard.ShowDialog(this) == DialogResult.OK) { }
                            }
                        }
                        catch (Exception e1)
                        {
                            this.Cursor = Cursors.Default;
                            HandleException(e1, InteractionQueryContainer.ApplicationName, this);
                        }
                    }
                }
                finally
                {
                    this.Cursor = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }

        private void play_MouseMove(object sender, MouseEventArgs e)
        {

            if (doesSelectedElementsIncludeVoiceOrScreen() && doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {

                if (play_MouseMove_Mode == 0 || play_MouseMove_Mode == 2 || play_MouseMove_Mode == 3)
                {
                    this.toolTip1.SetToolTip(this.play, BaseResources.GetString("PLAY_OR_VIEW"));
                    play_MouseMove_Mode = 1;
                }

            }

            else if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                if (play_MouseMove_Mode == 0 || play_MouseMove_Mode == 1 || play_MouseMove_Mode == 3)
                {
                    this.toolTip1.SetToolTip(this.play, BaseResources.GetString("VIEW"));
                    play_MouseMove_Mode = 2;
                }
            }
            else
            {
                if (play_MouseMove_Mode == 0 || play_MouseMove_Mode == 1 || play_MouseMove_Mode == 2)
                {
                    this.toolTip1.SetToolTip(this.play, BaseResources.GetString("PLAY"));
                    play_MouseMove_Mode = 3;
                }

            }

        }

        private void btnPlayChart_MouseMove(object sender, MouseEventArgs e)
        {
            if (doesSelectedChartElementsIncludeVoiceOrScreen() && doesSelectedChartElementsIncludeEmailWebOrChatOrSms())
                this.toolTip1.SetToolTip(this.btnPlayChart, BaseResources.GetString("PLAY_OR_VIEW"));
            else if (doesSelectedChartElementsIncludeEmailWebOrChatOrSms())
                this.toolTip1.SetToolTip(this.btnPlayChart, BaseResources.GetString("VIEW"));
            else
                this.toolTip1.SetToolTip(this.btnPlayChart, BaseResources.GetString("PLAY"));
        }

        #endregion // Mouse

        #region Graph
        private void btnInteractionGraph_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (m_interactionActiveView == QUANTITY_CHART_VIEW &&
                    interactionChart.ChartSelectedMode == SelectedMode.InteractionGraph)
                    return;
                interactionChart.ChartSelectedMode = SelectedMode.InteractionGraph;
                m_interactionActiveView = QUANTITY_CHART_VIEW;
                btnInteractionGraph.Selected = true;
                btnDurationGraph.Selected = false;
                btnTimeLineGraph.Selected = false;
                btnInteractionScatterGraph.Selected = false;
                PopulateInteractionGraph();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnDurationGraph_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (m_interactionActiveView == DURATION__CHART_VIEW &&
                    interactionChart.ChartSelectedMode == SelectedMode.DurationGraph)
                    return;
                interactionChart.ChartSelectedMode = SelectedMode.DurationGraph;
                m_interactionActiveView = DURATION__CHART_VIEW;
                btnInteractionGraph.Selected = false;
                btnDurationGraph.Selected = true;
                btnTimeLineGraph.Selected = false;
                btnInteractionScatterGraph.Selected = false;
                PopulateDurationGraph();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnTimeLineGraph_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (m_interactionActiveView == TIME_CHART_VIEW &&
                    interactionChart.ChartSelectedMode == SelectedMode.TimeLineGraph)
                    return;
                interactionChart.ChartSelectedMode = SelectedMode.TimeLineGraph;
                m_interactionActiveView = TIME_CHART_VIEW;
                btnInteractionGraph.Selected = false;
                btnDurationGraph.Selected = false;
                btnTimeLineGraph.Selected = true;
                btnInteractionScatterGraph.Selected = false;
                PopulateTimeLineGraph();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnInteractionScatterGraph_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (m_interactionActiveView == SCATTER_CHART_VIEW &&
                    interactionChart.ChartSelectedMode == SelectedMode.ScatterInteractionGraph)
                    return;
                interactionChart.ChartSelectedMode = SelectedMode.ScatterInteractionGraph;
                m_interactionActiveView = SCATTER_CHART_VIEW;
                btnInteractionGraph.Selected = false;
                btnDurationGraph.Selected = false;
                btnTimeLineGraph.Selected = false;
                btnInteractionScatterGraph.Selected = true;
                PopulateInteractionScatterGraph();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        #endregion // Graph

        #region General
        private void graphView_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                graphView.Selected = true;
                ManagedGraphViewClicked();

                if (!isChartLoaded)
                {
                    queryChart = interactionChart;
                    interactionChart.UpdateInteractionChart += new UpdateInteractionChartHandler(PopulateChart);
                    //get the interaction display options and load the chart
                    IUserSettingsSystem system = QueryFacadeFactory.GetUserSettingsSystem(Token);
                    DisplayOptionsData displayOptionsData = system.GetDisplayOptionsForInteractions();
                    LoadChart(displayOptionsData);
                    isChartLoaded = true;
                }

                UpdateActiveView();


                if (m_queryChartResults == null)
                    RunQueryForChart();
                //Select Filter pane
                queryChart.Select();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }
        #endregion // General

        #region PopUp Menu

        protected virtual void operationsMenu_Popup(object sender, EventArgs e)
        {
            menuItemCustomerData.Visible = false;//CUSTOMER_ENTITY_SHUTDOWN

            menuItemCustomerData.Enabled = true;
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                menuItemPreview.Visible = true;
                menuItemCreateClip.Visible = true;
                menuItemViewFeedback.Visible = true;
                menuItemSendMail.Visible = true;
                menuItemSave.Visible = true;
                menuItemAnalyze.Visible = true;
                menuItemDCATrain.Visible = true;
                menuItemRetrieve.Visible = true;
                menuItemSttAnalyze.Visible = true;
                menuItemSttTextViewer.Visible = true;
                menuItemExtendRetention.Visible = true;
                menuItemSeperator6.Visible = true;
                CheckLicenseForOperationButtons();
            }
            //User Flag Menu
            string strUserFlagColumnName = columnsDetails.ConvertToAliasAndReplaceComma(USER_FLAG_COLUMN);
            GridColumn userFlagColumn = GridView.Columns.ColumnByFieldName(strUserFlagColumnName);

            //if column exists in the grid view then show the menu item
            if (userFlagColumn != null) menuItemUserFlag.Enabled = true;
            else menuItemUserFlag.Enabled = false;

            //Task Flag Menu
            string strTaskFlagColumnName = columnsDetails.ConvertToAliasAndReplaceComma(TASK_FLAG_COLUMN);
            GridColumn taskFlagColumn = GridView.Columns.ColumnByFieldName(strTaskFlagColumnName);
            
            int selectedNum = GetSelectedElementsWithUser().Length;

            //The default, don't display enrollment status update results menu item buttons
            //Ziv
            menuItemSendInteractionsBackToEnrollment.Visible = false;
            menuItemConfirmInteractionsEnrollmentStatus.Visible = false;

            //if column exists in the grid view then show the menu item
            if (taskFlagColumn != null && selectedNum > 0)
            {
                menuItemSetTaskFlag.Enabled = true;

                InvestigationFlags flag;

                string strCategoryFlagAliasName = columnsDetails.ConvertToAlias(DataEntities.TASK_FLAG_ID_COLUMN);

                foreach (int i in GridView.GetSelectedRows())
                {
                    flag = (InvestigationFlags)GridView.GetDataRow(i)[strCategoryFlagAliasName];

                    if ((flag == InvestigationFlags.AutomaticallyRemoved) ||
                        (flag == InvestigationFlags.ManuallyApprovedAndAutomaticallyRemoved) ||
                        (flag == InvestigationFlags.ManuallyApprovedImportantAndAutomaticallyRemoved) ||
                        (flag == InvestigationFlags.ManuallyRemovedAndAutomaticllyRemoved))
                    {
                        menuItemSetTaskFlag.Enabled = false;
                        break;
                    }
                }
            }
            else
            {
                menuItemSetTaskFlag.Enabled = false;
            }

            //No selection was made
            if (selectedNum == 0)
            {
                menuItemEvaluateAgent.Enabled = false;
                menuItemEvaluateCustomer.Enabled = false;
                menuItemCalibrate.Enabled = false;
                menuItemOpenEvaluation.Enabled = false;
                menuItemRetrieve.Enabled = false;
                menuItemSendMail.Enabled = false;
                menuItemDeleteSavedItems.Enabled = false;
                menuItemPlay.Enabled = false;
                menuItemPlayVideoAsVoice.Enabled = false;
                menuItemCreateClip.Enabled = false;
                menuItemCreateCoaching.Enabled = false;
                menuItemCreateNPMCoaching.Enabled = false;
                menuItemViewFeedback.Enabled = false;
                menuItemSendMail.Enabled = false;
                menuItemSave.Enabled = false;
                menuItemMarkAsQm.Enabled = false;
                menuItemAnalyze.Enabled = false;
                menuItemDCATrain.Enabled = false;
                menuItemRetrieve.Enabled = false;
                menuItemDeleteSavedItems.Enabled = false;
                menuItemUserFlag.Enabled = false;
                menuItemBusinessData.Enabled = false;
                menuItemSetTaskFlag.Enabled = false;
                menuItemSttAnalyze.Enabled = false;
                menuItemSttTextViewer.Enabled = false;
                menuItemCreateCoachingWithEmptyEvaluation.Enabled = false;
                menuItemCreateCoachingWithEmptyCalibration.Enabled = false;
                menuItemRequestPB.Enabled = false;
                menuItemPreview.Enabled = false;
                menuItemExtendRetention.Enabled = false;
                menuItemLitigationHold.Enabled = false;
                menuItemPlayChain.Enabled = false;
                menuItemShowRelatedCalls.Enabled = false;
                menuItemCopyAppLauncherLink.Enabled = false;
                menuItemCustomerData.Enabled = false;
                menuItemSendManualAlert.Enabled = false;
                menuItemSendInteractionsBackToEnrollment.Enabled = false;//Ziv
                menuItemConfirmInteractionsEnrollmentStatus.Enabled = false;//Ziv
                menuItemViewFizzback.Enabled = false;
                EnableGenericActionsMenuItems(false);
                menuItemExportInteractionId.Enabled = false;
                menuItemSeperator6.Visible = false;
            }
            else
            {
                menuItemExportInteractionId.Enabled = true;
                //Only Web
                if (doesSelectedElementsIncludeWeb())
                {
                    //Determine play action text 
                    if (doesSelectedElementsIncludeVoiceOrScreen())
                        menuItemPlay.Text = BaseResources.GetString("PLAY_OR_VIEW");
                    else
                        menuItemPlay.Text = BaseResources.GetString("VIEW");

                    //MenuItems enable
                    menuItemCreateCoaching.Enabled = true;

                    //MenuItems hide
                    menuItemPlayVideoAsVoice.Visible = false;
                    menuItemCalibrate.Visible = false;
                    menuItemOpenEvaluation.Visible = false;
                    menuItemEvaluateAgent.Visible = false;
                    menuItemEvaluateCustomer.Visible = false;
                    menuItemCreateClip.Visible = false;
                    menuItemViewFeedback.Visible = false;
                    menuItemSendMail.Visible = false;
                    menuItemSave.Visible = false;
                    menuItemAnalyze.Visible = false;
                    menuItemDCATrain.Visible = false;
                    menuItemRetrieve.Visible = false;
                    menuItemDeleteSavedItems.Visible = false;
                    menuItemSttAnalyze.Visible = false;
                    menuItemSttTextViewer.Visible = false;
                    menuItemCreateCoachingWithEmptyEvaluation.Visible = false;
                    menuItemCreateCoachingWithEmptyCalibration.Visible = false;
                    menuItemRequestPB.Visible = false;
                    menuItemPreview.Visible = false;
                    menuItemExtendRetention.Visible = false;
                    menuItemLitigationHold.Visible = false;
                    menuItemMarkAsQm.Visible = false;
                    menuItemSetTaskFlag.Visible = false;

                    //MenuItems show
                    menuItemCreateCoaching.Visible = true;

                    //Seperator lines
                    menuItemSeparator2.Visible = false;
                    menuItemSeparator3.Visible = true;
                    menuItemSeparator4.Visible = false;
                    menuItemSeparator5.Visible = false;
                    menuItemSeperator6.Visible = false;
                    menuItemCreateNPMCoaching.Visible = false;
                    menuItemSeparator7.Visible = false;

                    // Business data is only for segments
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                        menuItemBusinessData.Enabled = false;
                    else
                        menuItemBusinessData.Enabled = true;

                    // Operation not allowed for more than single selection
                    if (selectedNum > 1)
                    {
                        menuItemCustomerData.Enabled = false;
                        menuItemBusinessData.Enabled = false;
                        menuItemPlayChain.Enabled = false;
                    }
                    else
                        menuItemPlayChain.Enabled = !SharedInteractionResults.NexidiaInteractionsFeatures;
                }
                //Web, Email or Chat
                else if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
                {
                    //Determine play action text
                    if (doesSelectedElementsIncludeVoiceOrScreen())
                        menuItemPlay.Text = BaseResources.GetString("PLAY_OR_VIEW");
                    else
                        menuItemPlay.Text = BaseResources.GetString("VIEW");

                    //In case chat or email included in interactions - it should display "Save Interaction" instead of "Save Calls"
                    menuItemSave.Text = BaseResources.GetString("SAVE_INTERACTION");

                    //Checks if there is Save privileges
                    if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.SaveEmailInteractions))
                        menuItemSave.Visible = false;
                    else
                        menuItemSave.Visible = true;

                    //MenuItems enable
                    menuItemViewFizzback.Enabled = true;
                    menuItemPlay.Enabled = true;
                    menuItemCalibrate.Enabled = true;
                    menuItemOpenEvaluation.Enabled = true;
                    menuItemEvaluateAgent.Enabled = true;
                    menuItemEvaluateCustomer.Enabled = true;
                    menuItemCreateCoaching.Enabled = true;
                    menuItemMarkAsQm.Enabled = true;
                    menuItemPlayChain.Enabled = !SharedInteractionResults.NexidiaInteractionsFeatures;
                    menuItemShowRelatedCalls.Enabled = true;
                    menuItemCopyAppLauncherLink.Enabled = true;
                    menuItemDeleteSavedItems.Enabled = true;
                    menuItemCreateCoachingWithEmptyEvaluation.Enabled = true;
                    menuItemCreateCoachingWithEmptyCalibration.Enabled = true;
                    menuItemRequestPB.Enabled = true;
                    menuItemPreview.Enabled = true;
                    //MenuItems hide
                    menuItemPlayVideoAsVoice.Visible = false;
                    menuItemPreview.Visible = false;
                    menuItemCreateClip.Visible = false;
                    menuItemViewFeedback.Visible = false;
                    menuItemSendMail.Visible = false;
                    menuItemAnalyze.Visible = false;
                    menuItemDCATrain.Visible = false;
                    menuItemRetrieve.Visible = false;
                    menuItemSttAnalyze.Visible = false;
                    menuItemSttTextViewer.Visible = false;
                    menuItemCreateNPMCoaching.Visible = false;
                    menuItemSeparator7.Visible = false;
                    //MenuItems show
                    menuItemCalibrate.Visible = true;
                    menuItemOpenEvaluation.Visible = true;
                    menuItemEvaluateAgent.Visible = true;
                    menuItemEvaluateCustomer.Visible = true;
                    menuItemCreateCoaching.Visible = true;
                    menuItemCreateCoachingWithEmptyEvaluation.Visible = true;
                    menuItemCreateCoachingWithEmptyCalibration.Visible = true;
                    menuItemRequestPB.Visible = true;
                    menuItemExtendRetention.Visible = true;
                    menuItemMarkAsQm.Visible = true;
                    menuItemSetTaskFlag.Visible = true;
                    //Seperator lines
                    menuItemSeparator2.Visible = true;
                    menuItemSeparator3.Visible = true;
                    menuItemSeparator4.Visible = true;
                    menuItemSeparator5.Visible = true;
                    menuItemSeperator6.Visible = false;

                    // Litigation Hold and Business Data are only for segments
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        menuItemBusinessData.Enabled = false;
                        menuItemLitigationHold.Visible = false;
                    }
                    else
                    {
                        menuItemBusinessData.Enabled = true;
                        menuItemLitigationHold.Visible = true;
                    }

                    //More than one selection
                    if (selectedNum > 1)
                    {
                        //calibration is allowed only for single selection
                        menuItemCustomerData.Enabled = false;
                        menuItemCalibrate.Enabled = false;
                        menuItemOpenEvaluation.Enabled = false;
                        menuItemBusinessData.Enabled = false;
                        menuItemCreateCoachingWithEmptyCalibration.Enabled = false;
                        menuItemPlayChain.Enabled = false;
                        menuItemShowRelatedCalls.Enabled = false;

                        //evaluations of multiple selection is allowed only for interactions
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                        {
                            menuItemEvaluateAgent.Enabled = false;
                            menuItemEvaluateCustomer.Enabled = false;
                            menuItemCreateCoachingWithEmptyEvaluation.Enabled = false;
                        }
                    }
                }
                //Voice, screen or Unknown interactions
                else
                {
                    //Determine play action text
                    menuItemPlay.Text = BaseResources.GetString("PLAY");
                    menuItemSave.Text = BaseResources.GetString("SAVE_CALLS");

                    //MenuItems enable
                    menuItemViewFizzback.Enabled = true;
                    menuItemCalibrate.Enabled = true;
                    menuItemOpenEvaluation.Enabled = true;
                    menuItemEvaluateAgent.Enabled = true;
                    menuItemEvaluateCustomer.Enabled = true;
                    menuItemPlay.Enabled = true;
                    menuItemCreateClip.Enabled = true;
                    menuItemCreateCoaching.Enabled = true;
                    menuItemCreateNPMCoaching.Visible = m_bNeedToShowNpmButton;
                    menuItemCreateNPMCoaching.Enabled = m_bNeedToShowNpmButton;
                    menuItemSeparator7.Visible = m_bNeedToShowNpmButton;
                    menuItemViewFeedback.Enabled = true;
                    menuItemSendMail.Enabled = true;
                    menuItemSave.Enabled = true;
                    menuItemMarkAsQm.Enabled = true;
                    menuItemPlayChain.Enabled = !SharedInteractionResults.NexidiaInteractionsFeatures;
                    menuItemShowRelatedCalls.Enabled = true;
                    menuItemCopyAppLauncherLink.Enabled = true;
                    menuItemAnalyze.Enabled = true;
                    menuItemDCATrain.Enabled = !SharedInteractionResults.NexidiaInteractionsFeatures;
                    menuItemRetrieve.Enabled = true;
                    menuItemDeleteSavedItems.Enabled = true;
                    menuItemSttAnalyze.Enabled = true;
                    menuItemSttTextViewer.Enabled = true;
                    menuItemCreateCoachingWithEmptyEvaluation.Enabled = true;
                    menuItemCreateCoachingWithEmptyCalibration.Enabled = true;
                    menuItemRequestPB.Enabled = true;
                    menuItemPreview.Enabled = true;
                    menuItemSeperator6.Visible = menuItemExtendRetention.Visible;
                    menuItemExtendRetention.Enabled = true;
                    menuItemLitigationHold.Enabled = true;

                    //MenuItems show                    
                    menuItemPreview.Visible = true;
                    menuItemCreateClip.Visible = true;
                    menuItemViewFeedback.Visible = true;
                    menuItemSendMail.Visible = true;
                    menuItemAnalyze.Visible = true;
                    menuItemRetrieve.Visible = true;
                    menuItemSttAnalyze.Visible = true;
                    menuItemSttTextViewer.Visible = true;
                    menuItemCalibrate.Visible = true;
                    menuItemOpenEvaluation.Visible = true;
                    menuItemEvaluateAgent.Visible = true;
                    menuItemEvaluateCustomer.Visible = true;
                    menuItemCreateCoaching.Visible = true;
                    menuItemCreateCoachingWithEmptyEvaluation.Visible = true;
                    menuItemCreateCoachingWithEmptyCalibration.Visible = true;
                    menuItemRequestPB.Visible = true;
                    menuItemExtendRetention.Visible = true;
                    menuItemMarkAsQm.Visible = true;
                    menuItemSetTaskFlag.Visible = true;
                    //Seperator lines
                    menuItemSeparator1.Visible = true;
                    menuItemSeparator2.Visible = true;
                    menuItemSeparator3.Visible = true;
                    menuItemSeparator4.Visible = true;
                    menuItemSeperator6.Visible = true;


                    // If the selected items contain some interaction with video then show the Play voice only option
                    bool bNeedToShowPlayVoiceOnlyOption = doesSelectedElementsIncludeVideo();
                    menuItemPlayVideoAsVoice.Enabled = bNeedToShowPlayVoiceOnlyOption;
                    menuItemPlayVideoAsVoice.Visible = bNeedToShowPlayVoiceOnlyOption;

                    // Litigation Hold, business data and DCA tarin are only for segments
                    if (m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        menuItemBusinessData.Enabled = false;
                        menuItemDCATrain.Enabled = false;
                        menuItemDCATrain.Visible = false;
                        menuItemLitigationHold.Visible = false;
                        menuItemSendManualAlert.Enabled = false;
                        menuItemSendManualAlert.Visible = false;
                        menuItemSendInteractionsBackToEnrollment.Enabled = false;//Ziv
                        menuItemSendInteractionsBackToEnrollment.Visible = false;//Ziv
                        menuItemConfirmInteractionsEnrollmentStatus.Enabled = false;//Ziv
                        menuItemConfirmInteractionsEnrollmentStatus.Visible = false;//Ziv
                    }
                    else
                    {
                        menuItemBusinessData.Enabled = true;
                        menuItemDCATrain.Enabled = !SharedInteractionResults.NexidiaInteractionsFeatures;
                        menuItemDCATrain.Visible = true;
                        menuItemLitigationHold.Visible = true;
                        menuItemSendManualAlert.Enabled = true;
                        menuItemSendManualAlert.Visible = true;
                        if (DoesEnrollmentActionShouldAppear())
                        {
                            menuItemSendInteractionsBackToEnrollment.Enabled = true;//Ziv
                            menuItemSendInteractionsBackToEnrollment.Visible = true;//Ziv
                            menuItemConfirmInteractionsEnrollmentStatus.Enabled = true;//Ziv
                            menuItemConfirmInteractionsEnrollmentStatus.Visible = true;//Ziv
                        }
                    }

                    if (selectedNum > 1)
                    {
                        //calibration is allowed only for single selection
                        menuItemCustomerData.Enabled = false;
                        menuItemCalibrate.Enabled = false;
                        menuItemBusinessData.Enabled = false;
                        menuItemCreateCoachingWithEmptyCalibration.Enabled = false;
                        menuItemPlayChain.Enabled = false;

                        //evaluations of multiple selection is allowed only for interactions
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                        {
                            menuItemEvaluateAgent.Enabled = false;
                            menuItemEvaluateCustomer.Enabled = false;
                            menuItemCreateCoachingWithEmptyEvaluation.Enabled = false;
                        }
                    }
                    CheckLicenseForOperationButtons();
                }
                EnableGenericActionsMenuItems(true);
            }
            //Check if it's saved item if not hide delete saved item menu.
            if (m_criteriaData != null && m_criteriaData.FolderId > -1)
            {
                menuItemSeparator5.Visible = true;
                menuItemDeleteSavedItems.Visible = true;
            }
            else
            {
                menuItemSeparator5.Visible = false;
                menuItemDeleteSavedItems.Visible = false;
            }

            AddToSavedItemsEnabled = selectedNum > 0;
        }

        #endregion // PopUp Menu

        private void menuItemCreateCoachingPackageWithEmptyEvaluation_Click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;
                IViewer coachForm = ExternalViewer.GetViewer(ViewerType.Coaching);
                if (coachForm == null)
                {
                    string msg = BaseResources.GetString("CANT_RETRIEVE_COACHING_VIEWER");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    return;
                }
                LongIdWithSiteAndServer[] calls = GetLongSelectedElements();
                bool res = false;
                if (calls.Length > 0)
                {
                    CoachingPackageParameters coachingParams;
                    if (m_searchMode == QuerySearchMode.Segments)
                    {
                        coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithEmptyEvaluation, calls, null);
                        res = coachForm.Init(coachingParams);
                    }
                    else
                    {
                        coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithEmptyEvaluation, null, calls[0]);
                        res = coachForm.Init(coachingParams);
                    }
                }
                else
                {
                    noAttachmentCoachingMsg();
                }

                if (res)
                {
                    coachForm.ShowViewer();
                }
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnCreateNPMPackage_Click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();

                Cursor.Current = Cursors.WaitCursor;

                // Get Selected Item
                LongIdWithSiteAndServer[] calls = GetLongSelectedElements();

                #region Validation Checks

                // Check if there is selected items
                if (calls == null || calls.Length == 0)
                    return;

                // Check if the selected items contains Text interaction
                if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
                {
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_VERBATIM"), null, this, -1);
                    return;
                }

                #endregion

                NPMCoachingPackageData actionRecordData;

                try
                {
                    // Get needed Meta data of selected interactions for action params  
                    ICommonInteractionQueryExceuterSystem queryExecuterSystem = (ICommonInteractionQueryExceuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Interaction);
                    actionRecordData = queryExecuterSystem.GetNPMCoachingPackageData(calls, m_searchMode);
                }
                catch (Exception ex)
                {
                    string msg = BaseResources.GetString("CANNOT_GET_DATA");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, ex, this, -1);
                    return;
                }

                // Generate NPMCoachingPackage Action Record from the Dataset
                NPMCoachingPackageActionRecord npmActionRecord = ConvertNPMActionRecord(actionRecordData);

                // Generate JSON Parameter from the Action Record
                string strJsonNPMActionRecord = JsonConvert.SerializeObject(npmActionRecord);

                // Launch NPM Create Coaching Web Form
                LaunchNPMWebForm(strJsonNPMActionRecord);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

        }

        private void LaunchNPMWebForm(string strPostParams)
        {
            const int MAX_URL_LEN = 2083;

            // Get the HTTP Method in order to know which url to build
            string strHttpMethod = m_hashNpmFormSettings[SAFieldNames.NPM_HTTP_METHOD].ToString();

            // Add The parameter name Before the Json param
            strPostParams = "ACTION_RECORD=" + strPostParams;

            // Build the URL to launch
            string strNpmUrl = GetNpmURL(strHttpMethod, strPostParams);

            if (strNpmUrl.Length > MAX_URL_LEN)
            {
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("URL_IS_TOO_LONG"), null, this, -1);
                return;
            }

            // Launch Web browser with the action_record param
            using (WebBrowser webBrowser = new WebBrowser())
            {

                byte[] postParams = null;

                // Check if the selected HTTP Method is post and is so build the Post params bytes array
                if (strHttpMethod == "POST")
                {
                    System.Text.Encoding utfEnc = System.Text.Encoding.UTF8;
                    postParams = utfEnc.GetBytes(strPostParams);
                }

                // Launch Internet Explorer with the PM Form URL 
                webBrowser.Navigate(strNpmUrl,
                                    "_BLANK",
                                    postParams,
                                    "Content-Type: application/x-www-form-urlencoded" + Environment.NewLine);
            }
        }

        private string GetNpmURL(string strHTTPMethod, string strPostParams)
        {
            StringBuilder strFinalURL = new StringBuilder();

            string strNpmHostName = m_hashNpmFormSettings[SAFieldNames.NPM_HOSTNAME].ToString();
            string strNpmFormLocation = m_hashNpmFormSettings[SAFieldNames.NPM_FORM_LOCATION].ToString();
            string strNpmPort = m_hashNpmFormSettings[SAFieldNames.NPM_PORT].ToString();

            // Check if the hostname already contains the http:// string
            // if not - add it to the url string
            if (!strNpmHostName.StartsWith("http://") && !strNpmHostName.StartsWith("https://"))
                strFinalURL.Append("http://");

            // Add the hostname after the http://
            strFinalURL.Append(strNpmHostName);

            // Check if the user set the port and add to the url 
            // for example http://nice.com:2033
            if (!string.IsNullOrEmpty(strNpmPort))
                strFinalURL.Append(":" + strNpmPort);

            // Check if the PM Form location already starts with / and if not add it
            if (!strNpmFormLocation.StartsWith("/"))
                strFinalURL.Append("/");

            // Append the form locations to the url
            strFinalURL.Append(strNpmFormLocation);

            // if the selected HTTP Method is GET the append the ACTION_RECORD Parameter to the url as a GET Parameter
            if (strHTTPMethod == "GET")
            {
                strFinalURL.Append("?");
                strFinalURL.Append(strPostParams);
            }

            // Return the final URL String
            return strFinalURL.ToString();
        }

        private NPMCoachingPackageActionRecord ConvertNPMActionRecord(NPMCoachingPackageData dsNPMCoachingPackageData)
        {
            NPMCoachingPackageActionRecord convertedActionRecord = new NPMCoachingPackageActionRecord();

            // Build Recording List
            foreach (NPMCoachingPackageData.tblInteractionRow currRow in dsNPMCoachingPackageData.tblInteraction)
            {
                NPMRecordingListItem recordingItem = new NPMRecordingListItem();
                recordingItem.interactionId = currRow.iInteractionID;
                recordingItem.interactionDateTime = String.Format("{0:yyyy-MM-ddTHH:mm:ssZ}", currRow.dtInteractionGMTStartTime);
                recordingItem.interactionDuration = new TimeSpan(0, 0, (int)Math.Round(new TimeSpan(currRow.biInteractionDuration).TotalSeconds)).ToString();
                recordingItem.siteId = currRow.iSiteID;
                recordingItem.systemName = currRow.systemName;
                recordingItem.userDisplayName = currRow.nvcFullName;
                recordingItem.userId = currRow.iInitiatorUserID;
                recordingItem.isComplete = m_searchMode == QuerySearchMode.CompleteCall ? true : false;

                convertedActionRecord.recordingList.Add(recordingItem);
            }

            // Check if the selected items has multiple agants
            // If So, set the "emplyee" as null
            DataTable dtDistinctAgents = dsNPMCoachingPackageData.tblInteraction.DefaultView.ToTable(true,
                                                                        dsNPMCoachingPackageData.tblInteraction.nvcOsLoginColumn.ColumnName);

            if (dtDistinctAgents.Rows.Count == 1)
            {
                convertedActionRecord.employee =
                    dtDistinctAgents.Rows[0][dsNPMCoachingPackageData.tblInteraction.nvcOsLoginColumn.ColumnName].ToString();
            }

            return convertedActionRecord;
        }

        private void noAttachmentCoachingMsg()
        {
            string msg = BaseResources.GetString("NO_ATTACHMENT_TO_COACHING");
            string[] suggestedAction = { BaseResources.GetString("NO_ATTACHMENT_TO_COACHING_SUGGESTED_ACTION") };
            StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InsufficientData, msg, suggestedAction, null, null, this, -1);
        }

        private void menuItemCreateCoachingPackageWithEmptyCalibration_Click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;
                IViewer coachForm = ExternalViewer.GetViewer(ViewerType.Coaching);
                if (coachForm == null)
                {
                    string msg = BaseResources.GetString("CANT_RETRIEVE_COACHING_VIEWER");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    return;
                }
                LongIdWithSiteAndServer[] calls = GetLongSelectedElements();
                bool res = false;
                if (calls.Length > 0)
                {
                    CoachingPackageParameters coachingParams;
                    if (m_searchMode == QuerySearchMode.Segments)
                    {
                        coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithEmptyCalibration, calls[0], false);
                        res = coachForm.Init(coachingParams);
                    }
                    else
                    {
                        coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithEmptyCalibration, calls[0], true);
                        res = coachForm.Init(coachingParams);
                    }
                }
                else
                {
                    noAttachmentCoachingMsg();
                }

                if (res)
                {
                    coachForm.ShowViewer();
                }
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void gridView2_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.Modifiers == (System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift))
            {
                int clickedCharValue = e.KeyValue;
                if (clickedCharValue >= 49 && clickedCharValue <= 57)
                {
                    int requestedColumnNumber = clickedCharValue - 49;
                    SortGrid(gridView2, requestedColumnNumber);
                }
            }
        }

        protected override void styledButtonResultsFocus_Click(object sender, System.EventArgs e)
        {
            if (m_searchMode == QuerySearchMode.CompleteCall)
            {
                base.styledButtonResultsFocus_Click(sender, e);
            }
            else
            {
                if (segResults.Visible)
                {
                    segResults.Focus();
                }
            }
        }

        #region User Flag Menu

        private void menuItemRemoveUserFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.RemoveFlag);
        }

        private void menuItemUserRedFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.RedFlag);
        }

        private void menuItemUserBlueFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.BlueFlag);
        }

        private void menuItemUserGreenFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.GreenFlag);
        }
        private void menuItemUserYellowFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.YellowFlag);
        }
        private void menuItemUserOrangeFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.OrangeFlag);
        }
        private void menuItemUserPurpleFlag_Click(object sender, EventArgs e)
        {
            menuItemSetUserFlag_Click((int)InteractionUserFlags.PurpleFlag);
        }

        #endregion

        #region Task Flag Menu

        private void menuItemNotReviewed_Click(object sender, EventArgs e)
        {
            menuItemSetTaskFlag_Click(InvestigationFlags.PendingReview);
        }

        private void menuItemRemoveFromCategory_Click(object sender, EventArgs e)
        {
            menuItemSetTaskFlag_Click(InvestigationFlags.Irrelevant);
        }

        private void menuItemApproveForCategory_Click(object sender, EventArgs e)
        {
            menuItemSetTaskFlag_Click(InvestigationFlags.ManuallyApproved);
        }

        private void menuItemFollowUp_Click(object sender, EventArgs e)
        {
            //In CC the follow-up is manually approved important
            menuItemSetTaskFlag_Click(InvestigationFlags.ManuallyApprovedImportant);
        }

        private void menuItemReviewed_Click(object sender, EventArgs e)
        {
            menuItemSetTaskFlag_Click(InvestigationFlags.Reviewed);
        }

        private void menuItemExtendRetention_Click(object sender, EventArgs e)
        {
            this.OnExtendRetentionClick();
        }

        #endregion

        #endregion // Event handling

        #region Entity Operation

        private bool PlayFromPreviewPane()
        {
            try
            {
                LongIdWithSiteAndServerAndUser[] callData = callInformation.GetSelectedElementsWithUser();

                // Check if there is any row selected
                if (callData.Length == 0)
                    return false;
                if (m_searchMode == QuerySearchMode.CompleteCall)
                    PlayCalls(callData, QuerySearchMode.Segments);
                else
                    PlayCalls(callData, QuerySearchMode.CompleteCall);
                return true;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        override protected void OnDefaultOperation(object sender, EventArgs e)
        {
            if (!m_HidePlay)
            {
                play_Click(sender, e);
            }
        }
        /// <summary>
        /// Play one or more calls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void play_Click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;
                panelInformation.AccessibleDescription = "Playing call";
                panelInformation.Focus();

                if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                {
                    // if play from preview succeeded the return
                    // else plat the selected interaction from the main grid
                    if (PlayFromPreviewPane())
                        return;
                }

                // Get the selected rows
                LongIdWithSiteAndServerAndUser[] callData;

                try
                {
                    callData = GetSelectedElementsWithUser();
                }
                catch (QueryPrivilegeException)
                {
                    return;
                }
                // Check if there is any row selected
                if (callData.Length == 0)
                    return;

                PlayCalls(callData, m_searchMode);

                UpdateTaskFlagAfterPlayFromGrid();

            }
            finally
            {
                Cursor.Current = Cursors.Default;
                panelInformation.AccessibleDescription = string.Empty;
            }
        }

        /// <summary>
        /// Play one or more calls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void playVoiceOnly_click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;
                panelInformation.AccessibleDescription = "Playing call";
                panelInformation.Focus();

                // Get the selected rows
                LongIdWithSiteAndServerAndUser[] callData;

                try
                {
                    callData = GetSelectedElementsWithUser();
                }
                catch (QueryPrivilegeException)
                {
                    return;
                }

                // Check if there is any row selected
                if (callData.Length == 0)
                    return;

                PlayCalls(callData, m_searchMode, true);

                UpdateTaskFlagAfterPlayFromGrid();

            }
            finally
            {
                Cursor.Current = Cursors.Default;
                panelInformation.AccessibleDescription = string.Empty;
            }
        }

        private void btnFindAudio_Click(object sender, EventArgs e)
        {
            FindAudioForm AudioForm = new FindAudioForm(Token, SystemAdminServerUrl);
            if (AudioForm.ShowDialog(this) == DialogResult.OK)
            { }

        }

        #region Play Chain
        private void menuItemPlayChain_Click(object sender, EventArgs e)
        {
            DisplayPlayChain();
        }

        #endregion
        private void menuItemShowRelatedCalls_Click(object sender, EventArgs e)
        {
            DisplayRelatedCalls();
        }

        private void menuItemCopyAppLauncherLink_Click(object sender, EventArgs e)
        {
            LongIdWithSiteAndServer[] elementsData = GetLongSelectedElements();

            string combinedUrl = string.Empty;

            for (int i = 0; i < elementsData.Length; i++)
            {
                LongIdWithSiteAndServer element = elementsData[i];

                try
                {
                    int searchMode = m_searchMode == QuerySearchMode.CompleteCall ? 1 : 0;
                    
                    string sysAdminHostName = SystemAdminServerUrl.Split(':')[0];
                    
                    string http = ResolverBase.IsSecurityModeActive() ? "https" : "http";
                    string strNpmHostName = m_hashNpmFormSettings[SAFieldNames.NPM_HOSTNAME].ToString();
                    
                    string url = string.Format(
                        "{0}://{1}/NiceApplications/Desktop/XbapApplications/NiceApplicationLauncher.xbap?RequestType=PlayInteraction&amp;SiteId={2}&amp;InteractionId={3}&QuerySearchMode={4}",
                        http,
                        sysAdminHostName,
                        element.SiteId,
                        element.Id,
                        searchMode);

                    combinedUrl += url;
                    if (i < elementsData.Length - 1)
                    {
                        combinedUrl += Environment.NewLine;
                    }
                }
                catch (Exception ex)
                {
                    string msg = BaseResources.GetString("FAILED_TO_COPY_LINK_FOR_PLAYBACK");
                    MessageWriter.WriteError(msg, ex);
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, ex, this, -1);
                }
            }
            
            Clipboard.SetText(combinedUrl);
            MessageWriter.WriteTrace("The link for playback was copied to the clipboard...");
        }

        private bool SaveFromPreviewPane()
        {
            LongIdWithSiteAndServerAndUser[] callData = callInformation.GetSelectedElementsWithUser();

            // Check if there is any row selected
            if (callData.Length == 0)
                return false;

            if (m_searchMode == QuerySearchMode.CompleteCall)
                InteractionsViewerFacade.SaveInteractions(callData, QuerySearchMode.Segments, LoginUser, SystemAdminServerUrl);
            else
                InteractionsViewerFacade.SaveInteractions(callData, QuerySearchMode.CompleteCall, LoginUser, SystemAdminServerUrl);
            return true;
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if save from preview succeeded - return
                        // else save the selected interaction from the main grid
                        if (SaveFromPreviewPane())
                            return;
                    }

                    // Get the selected rows
                    LongIdWithSiteAndServerAndUser[] callData;
                    try
                    {
                        callData = GetSelectedElementsWithUser();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }

                    // Check if there is any row selected
                    if (callData.Length == 0)
                        return;

                    InteractionsViewerFacade.SaveInteractions(callData, m_searchMode, LoginUser, SystemAdminServerUrl);
                }
                catch (Exception ex)
                {
                    MessageWriter.WriteError("Failed to Save Calls", ex);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }

        private bool SendFromPreviewPane()
        {
            LongIdWithSiteAndServerAndUser[] callData = callInformation.GetSelectedElementsWithUser();

            // Check if there is any row selected
            if (callData.Length == 0)
                return false;
            if (m_searchMode == QuerySearchMode.CompleteCall)
                SendCalls(callData, QuerySearchMode.Segments);
            else
                SendCalls(callData, QuerySearchMode.CompleteCall);
            return true;
        }

        private void send_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if send from preview succeeded the return
                        // else send the selected interaction from the main grid
                        if (SendFromPreviewPane())
                            return;
                    }

                    // Get the selected rows
                    LongIdWithSiteAndServerAndUser[] callData;

                    try
                    {
                        callData = GetSelectedElementsWithUser();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }
                    // Check if there is any row selected
                    if (callData.Length == 0)
                        return;

                    SendCalls(callData, m_searchMode);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        private void btnChartSend_Click(object sender, EventArgs e)
        {
            if (!doesSelectedChartElementsIncludeEmailWebOrChatOrSms())
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;

                    if (interactionChart.SelectedSeries == -1 && interactionChart.SelectedPoint == -1)
                        return;
                    if (interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == null
                        || interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == "")
                        return;
                    //Find the selected point
                    //IdWithSiteAndServerAndUser[] callData = new IdWithSiteAndServerAndUser[1];
                    LongIdWithSiteAndServerAndUser[] callData = new LongIdWithSiteAndServerAndUser[1];
                    //find details according to point tag
                    string pointTag = interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint];
                    string splitter = ";";
                    string[] tags = pointTag.Split(splitter.ToCharArray());

                    int siteId = Convert.ToInt32(tags[0]);
                    int serverId = Convert.ToInt32(tags[1]);
                    long interactionId = Convert.ToInt64(tags[2]);
                    int userId = Convert.ToInt32(tags[7]);
                    int mediaType = Convert.ToInt32(tags[9]);

                    callData[0] = new LongIdWithSiteAndServerAndUser(siteId, serverId, interactionId, userId);
                    SendCalls(callData, m_searchMode);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        private void btnRetrieve_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    // Get the selected rows
                    LongIdWithSiteAndServerAndUser[] callData;
                    QuerySearchMode searchModeLocal = m_searchMode;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        callData = callInformation.GetSelectedElementsWithUser();
                        if (m_searchMode == QuerySearchMode.CompleteCall)
                            searchModeLocal = QuerySearchMode.Segments;
                        else
                            searchModeLocal = QuerySearchMode.CompleteCall;
                    }

                    else
                    {
                        try
                        {
                            callData = GetSelectedElementsWithUser();
                        }
                        catch (QueryPrivilegeException)
                        {
                            return;
                        }

                    }
                    // Check if there is any row selected
                    if (callData.Length == 0)
                        return;

                    RetrieveCalls(callData, searchModeLocal);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        private void btnChartSave_Click(object sender, EventArgs e)
        {
            if (!doesSelectedChartElementsIncludeEmailWebOrChatOrSms())
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;

                    if (interactionChart.SelectedSeries == -1 && interactionChart.SelectedPoint == -1)
                        return;
                    if (interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == null
                        || interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == "")
                        return;
                    //Find the selected point
                    LongIdWithSiteAndServerAndUser[] callData = new LongIdWithSiteAndServerAndUser[1];
                    //find details according to point tag
                    string pointTag = interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint];
                    string splitter = ";";
                    string[] tags = pointTag.Split(splitter.ToCharArray());

                    int siteId = Convert.ToInt32(tags[0]);
                    int serverId = Convert.ToInt32(tags[1]);
                    long interactionId = Convert.ToInt64(tags[2]);
                    int userId = Convert.ToInt32(tags[7]);
                    int mediaType = Convert.ToInt32(tags[9]);

                    callData[0] = new LongIdWithSiteAndServerAndUser(siteId, serverId, interactionId, userId);

                    InteractionsViewerFacade.SaveInteractions(callData, m_searchMode, LoginUser, SystemAdminServerUrl);
                }
                catch (Exception ex)
                {
                    MessageWriter.WriteError("Failed to Save Calls from chart button", ex);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
            {
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information,
                                        QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
            }
        }
        private void btnPlayChart_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                if (interactionChart.SelectedSeries == -1 && interactionChart.SelectedPoint == -1)
                    return;
                //Find the selected point
                LongIdWithSiteAndServerAndUser[] callData = new LongIdWithSiteAndServerAndUser[1];
                if (interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == null
                    || interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] == "")
                    return;
                //find details according to point tag
                string pointTag = interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint];
                string splitter = ";";
                string[] tags = pointTag.Split(splitter.ToCharArray());

                int siteId = Convert.ToInt32(tags[0]);
                int serverId = Convert.ToInt32(tags[1]);
                long interactionId = Convert.ToInt64(tags[2]);
                int userId = Convert.ToInt32(tags[7]);
                int mediaType = Convert.ToInt32(tags[9]);

                callData[0] = new LongIdWithSiteAndServerAndUser(siteId, serverId, interactionId, userId);
                PlayCalls(callData, m_searchMode);
                if (m_searchMode == QuerySearchMode.Segments)
                    UpdateTaskFlagAfterPlayFromChart(new LongIdWithSiteAndServer(siteId, serverId, interactionId));
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnChartAbort_Click(object sender, EventArgs e)
        {
            OnQueryAbort();
        }

        /// <summary>
        /// The method init the calls for analyze, and return true if the search mode is contact
        /// </summary>
        /// <param name="callData">array of IdWithSiteAndServerAndUser</param>
        /// <returns>true if the search mode is contact, and init the calls to analyze</returns>
        protected override bool InitCallsForAnalyze(out LongIdWithSiteAndServerAndUser[] callData)
        {
            bool isContact;
            if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
            {
                callData = callInformation.GetSelectedElementsWithUser();
                isContact = (m_searchMode == QuerySearchMode.Segments) ? true : false;
            }
            else
            {
                // Get selected rows
                callData = GetSelectedElementsWithUser();
                isContact = (m_searchMode == QuerySearchMode.CompleteCall) ? true : false;
            }
            return isContact;
        }
        private bool EvaluateAgentFromPreviewPane()
        {
            LongIdWithSiteAndServer[] callData = callInformation.GetSelectedElements();

            // Check if there is any row selected
            if (callData.Length == 0)
                return false;

            if (callData.Length > 1 && m_searchMode == QuerySearchMode.Segments)
            {
                string msg = InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_COMPLETE_CALL");
                string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_COMPLETE_CALL_SUGGESTED_ACTION") };
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggestedActions, null, null, this, -1);
                return true;
            }

            if (m_searchMode == QuerySearchMode.CompleteCall)
                EvaluateCalls(callData, QuerySearchMode.Segments, EvaluationType.Agent);
            else if (m_searchMode == QuerySearchMode.Segments)
                EvaluateCalls(callData, QuerySearchMode.CompleteCall, EvaluationType.Agent);
            return true;
        }

        private bool EvaluateCustomerFromPreviewPane()
        {
            LongIdWithSiteAndServer[] callData = callInformation.GetSelectedElements();

            // Check if there is any row selected
            if (callData.Length == 0)
                return false;

            if (callData.Length > 1 && m_searchMode == QuerySearchMode.Segments)
            {
                string msg = InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_COMPLETE_CALL");
                string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_COMPLETE_CALL_SUGGESTED_ACTION") };
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggestedActions, null, null, this, -1);
                return true;
            }
            if (m_searchMode == QuerySearchMode.CompleteCall)
                EvaluateCalls(callData, QuerySearchMode.Segments, EvaluationType.Customer);
            else if (m_searchMode == QuerySearchMode.Segments)
                EvaluateCalls(callData, QuerySearchMode.CompleteCall, EvaluationType.Customer);
            return true;
        }

        private bool CalibrateFromPreviewPane()
        {

            LongIdWithSiteAndServer[] callData = callInformation.GetSelectedElements();

            // Check if there is any row selected
            if (callData.Length == 0)
                return false;

            if (callData.Length > 1)
            {
                string msg = InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_ROWS_FOR_CALIBRATE");
                string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_ROWS_FOR_CALIBRATE_SUGGESTED_ACTION") };
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggestedActions, null, null, this, -1);
                return true;
            }

            if (m_searchMode == QuerySearchMode.CompleteCall)
                EvaluationSelector(callData[0], QuerySearchMode.Segments, ViewerMethodType.Calibration);
            else
                EvaluationSelector(callData[0], QuerySearchMode.CompleteCall, ViewerMethodType.Calibration);
            return true;
        }

        /// <summary>
        /// Open the evaluator for selected calls
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible &&
                        callInformationFocused &&
                        callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        bool result = false;
                        if (sender == btnEvaluateAgent || sender == menuItemEvaluateAgent)
                            result = EvaluateAgentFromPreviewPane();
                        else if (sender == btnEvaluateCustomer || sender == menuItemEvaluateCustomer)
                            result = EvaluateCustomerFromPreviewPane();
                        if (result)
                            return;
                    }

                    // Get the selected rows
                    LongIdWithSiteAndServer[] callData;
                    try
                    {
                        callData = GetLongSelectedElements();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }

                    // Check if there is any row selected
                    if (callData == null || callData.Length == 0)
                        return;

                    if (callData.Length > 1 && m_searchMode == QuerySearchMode.CompleteCall)
                    {
                        string msg = InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_COMPLETE_CALL");
                        string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_COMPLETE_CALL_SUGGESTED_ACTION") };
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggestedActions, null, null, this, -1);
                        return;
                    }

                    if (sender == btnEvaluateAgent || sender == menuItemEvaluateAgent)
                        EvaluateCalls(callData, m_searchMode, EvaluationType.Agent);
                    else if (sender == btnEvaluateCustomer || sender == menuItemEvaluateCustomer)
                        EvaluateCalls(callData, m_searchMode, EvaluationType.Customer);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }

        private void btnEvaluateChart_Click(object sender, EventArgs e)
        {
            if (!doesSelectedChartElementsIncludeWeb())
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;
                    if (interactionChart.SelectedSeries == -1 && interactionChart.SelectedPoint == -1)
                        return;
                    if (
                        interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] ==
                        null
                        ||
                        interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint] ==
                        "")
                        return;
                    //Find the selected point
                    LongIdWithSiteAndServer[] callData = new LongIdWithSiteAndServer[1];
                    //find details according to point tag
                    string pointTag =
                        interactionChart.ToolTipArray[interactionChart.SelectedSeries, interactionChart.SelectedPoint];
                    string splitter = ";";
                    string[] tags = pointTag.Split(splitter.ToCharArray());

                    int siteId = Convert.ToInt32(tags[0]);
                    int serverId = Convert.ToInt32(tags[1]);
                    long interactionId = Convert.ToInt64(tags[2]);
                    int mediaType = Convert.ToInt32(tags[9]);

                    callData[0] = new LongIdWithSiteAndServer(siteId, serverId, interactionId);

                    if (sender == btnEvaluateAgentChart)
                        EvaluateCalls(callData, m_searchMode, EvaluationType.Agent);
                    //else if (sender == btnEvaluateCustomerChart)
                    //	EvaluateCalls(callData, searchMode,EvaluationType.Customer);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information,
                                        QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"),
                                        null, this, -1);
        }

        private void EvaluateCalls(LongIdWithSiteAndServer[] callData, QuerySearchMode querySearchMode, EvaluationType evalType)
        {
            if (callData == null)
                return;

            IViewer evaluator = ExternalViewer.GetViewer(ViewerType.Evaluator);
            if (evaluator == null)
            {
                string msg = InteractionQueryContainer.InteractionResources.GetString("CANT_RETRIEVE_EVALUATION_VIEWER");
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                return;
            }
            EvaluatorViewerParameters parameters = null;

            if (evalType == EvaluationType.Agent)
            {
                if (querySearchMode == QuerySearchMode.Segments)
                {
                    parameters = new EvaluatorViewerParameters(ViewerMethodType.AgentEvaluationInteraction, callData);
                }
                else if (querySearchMode == QuerySearchMode.CompleteCall)
                {
                    parameters = new EvaluatorViewerParameters(ViewerMethodType.AgentEvaluationContact, callData[0]);

                }
            }
            else if (evalType == EvaluationType.Customer)
            {
                if (querySearchMode == QuerySearchMode.Segments)
                {
                    parameters = new EvaluatorViewerParameters(ViewerMethodType.CustomerEvaluationInteraction, callData);

                }
                else if (querySearchMode == QuerySearchMode.CompleteCall)
                {
                    parameters = new EvaluatorViewerParameters(ViewerMethodType.CustomerEvaluationContact, callData[0]);
                }
            }

            if (evaluator.Init(parameters))
                evaluator.ShowViewer();
        }

        private void btnExtendRetention_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
                this.OnExtendRetentionClick();
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }

        private void OnExtendRetentionClick()
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;

                if (m_searchMode == QuerySearchMode.CompleteCall)
                {
                    string msg = InteractionQueryContainer.InteractionResources.GetString("CANNOT_EXTEND_RETENTION_FOR_COMPLETE_CALL");
                    StyledMessageBoxEx.ShowInfo(StyledMessageBoxEx.MessageCategory.Information, msg, this);
                    return;
                }

                LongIdWithSiteAndServer[] selected = GetLongSelectedElements();
                if (selected == null || selected.Length <= 0)
                    return;

                IViewer extendRetentionForm = ExternalViewer.GetViewer(ViewerType.Retention);

                if (extendRetentionForm == null)
                {
                    string msg = BaseResources.GetString("CANT_RETRIEVE_EXTEND_RETENTION_VIEWER");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    return;
                }

                bool res = false;

                if (selected.Length > 0)
                {
                    res = extendRetentionForm.Init(selected);

                    if (res)
                        extendRetentionForm.ShowViewer();
                }
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnViewRetentionRequests_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
                this.OnViewRetentionRequestsClick();
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }

        private void OnViewRetentionRequestsClick()
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;

                IViewer requestViewer = ExternalViewer.GetViewer(ViewerType.ExtendRetentionStatus);

                if (requestViewer == null)
                {
                    string msg = BaseResources.GetString("CANT_RETRIEVE_RETENTION_STATUS_VIEWER");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    return;
                }

                bool res = false;

                res = requestViewer.Init(null);

                if (res)
                    requestViewer.ShowViewer();
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnOpenEvaluation_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;
                    panelInformation.AccessibleDescription = "Open Evaluations";
                    panelInformation.Focus();
                    panelInformation.AccessibleDescription = string.Empty;


                    // Get the selected rows
                    LongIdWithSiteAndServer[] callData;
                    try
                    {
                        callData = GetLongSelectedElements();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }

                    if (callData.Length == 0)
                        return;

                    if (callData.Length > 1)
                    {
                        string msg = InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_ROWS_FOR_OPENING_EVALUATION");
                        string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_ROWS_FOR_OPEN_EVALUATION_SUGGESTED_ACTION") };
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggestedActions, null, null, this, -1);
                        return;
                    }

                    EvaluationSelector(callData[0], m_searchMode, ViewerMethodType.OpenEvaluations);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                    panelInformation.AccessibleDescription = string.Empty;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }
        private void btnCalibrate_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;
                    panelInformation.AccessibleDescription = "Opening calibration form";
                    panelInformation.Focus();
                    panelInformation.AccessibleDescription = string.Empty;

                    if (callInformation.Visible &&
                        callInformationFocused &&
                        callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        bool result = false;
                        if (sender == btnCalibrate || sender == menuItemCalibrate)
                            result = CalibrateFromPreviewPane();
                        if (result)
                            return;
                    }

                    // Get the selected rows
                    LongIdWithSiteAndServer[] callData;
                    try
                    {
                        callData = GetLongSelectedElements();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }

                    if (callData.Length == 0)
                        return;

                    if (callData.Length > 1)
                    {
                        string msg = InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_ROWS_FOR_CALIBRATE");
                        string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("SELECT_ONE_ROWS_FOR_CALIBRATE_SUGGESTED_ACTION") };
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggestedActions, null, null, this, -1);
                        return;
                    }

                    EvaluationSelector(callData[0], m_searchMode, ViewerMethodType.Calibration);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                    panelInformation.AccessibleDescription = string.Empty;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }

        private void EvaluationSelector(LongIdWithSiteAndServer data, QuerySearchMode mode, ViewerMethodType methodType)
        {
            EvaluatedObjectType evaluationType;

            if (mode == QuerySearchMode.Segments)
                evaluationType = EvaluatedObjectType.Interaction;
            else if (mode == QuerySearchMode.CompleteCall)
                evaluationType = EvaluatedObjectType.Contact;
            else
                return; //can throw exception instead

            IViewer evaluator = ExternalViewer.GetViewer(ViewerType.Evaluator);
            if (evaluator == null)
            {
                string msg = InteractionQueryContainer.InteractionResources.GetString("CANT_RETRIEVE_EVALUATION_VIEWER");
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                return;
            }

            EvaluatorViewerParameters parameters = new EvaluatorViewerParameters(methodType, data, evaluationType);
            if (evaluator.Init(parameters))
                evaluator.ShowViewer();
        }

        protected void PerformOperation(PlaybackOperation PlaybackOperation, LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode _searchMode, bool bPreview)
        {
            PlaybackRequest PBRequest = null;
            try
            {
                if (_searchMode == QuerySearchMode.Segments)
                {
                    PBRequest = PlaybackRequest.CreateForPlayInteractions(callData, LoginUser, Token, SystemAdminServerUrl);
                }
                else
                {
                    PBRequest = PlaybackRequest.CreateForPlayContacts(callData, LoginUser, Token, SystemAdminServerUrl);
                }

                if (CAFilterData != null)
                {
                    PBRequest.Filter = CAFilterData.GetXml();
                }

                int[] taskIDs = ExtractTaskID();
                if (taskIDs[0] > 0)
                {
                    PBRequest.CategoryID = taskIDs[0];
                }

                PBRequest.ShouldNotifyOnRetrieve = true;
                PBRequest.IsPreview = bPreview;

                switch (PlaybackOperation)
                {
                    case PlaybackOperation.Play:
                        PlayerFacade.Play(PBRequest);
                        break;
                    case PlaybackOperation.SendEmail:
                        PlayerFacade.Send(PBRequest);
                        break;
                    case PlaybackOperation.Retrieve:
                        PlayerFacade.Retrieve(PBRequest);
                        break;
                }
            }
            catch (Exception e)
            {
                HandleException(e);
                return;
            }
        }

        #endregion // Entity Operation

        #region Play Operations

        protected string GetSearchTextFormula()
        {
            string filterXML = null;

            if (FreeTextWordsIDs != null && FreeTextWordsIDs.Rows.Count > 0)// formula exists
            {
                int iCertainty = -1;
                if (textBoxFreeTextCertainty.Text != "")
                {
                    iCertainty = Convert.ToInt32(textBoxFreeTextCertainty.Text);
                }

                DataTable wordsTable = null;
                string freeTextFormula = "";
                string strOperator = "OR";
                switch (cmbSearchType.SelectedIndex)
                {
                    //if the selcted index is "Any Word" then the operatot between words will be "OR"
                    case 0:
                    default:
                        strOperator = "OR";
                        break;
                    //if the selcted index is "All Words" then the operatot between words will be "AND"
                    case 1:
                        strOperator = "AND";
                        break;
                    //if the selcted index is "Exact Phrase" then add the text as one word
                    case 2:
                        {
                            int id = (int)FreeTextWordsIDs.Rows[0]["iID"];
                            freeTextFormula = "{" + id.ToString() + ",2}";

                            wordsTable = GetNewWordsDataTable();
                            wordsTable = AddWordsDataRow(wordsTable, (int)ItemInfoType.FreeText, textBoxFreeText.Text.Trim(), id, iCertainty);

                            FilterCriteriaData textWordsCriteriaData =
                                FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.TextWordsComplexType,
                                                                                (int)
                                                                                FilterType.WordSpottingInteractionFilter);

                            textWordsCriteriaData.TextWordsCriteriaData.Formula = freeTextFormula;
                            textWordsCriteriaData.TextWordsCriteriaData.ElementsConditionData = wordsTable;

                            filterXML = textWordsCriteriaData.TextWordsCriteriaData.InnerXml;
                            break;
                        }
                }

                if (cmbSearchType.SelectedIndex != 2)
                {
                    freeTextFormula = string.Empty;// "{" + id.ToString() + ",2}";
                    int wordsCount = FreeTextWordsIDs.Rows.Count;
                    for (int i = 0; i < wordsCount; i++)
                    {
                        DataRow row = FreeTextWordsIDs.Rows[i];
                        int id = (int)row["iID"];

                        freeTextFormula += " {" + id.ToString() + ",2} " + strOperator + "";
                    }

                    // remove last strOperator
                    if (freeTextFormula.EndsWith(strOperator))
                    {
                        freeTextFormula = freeTextFormula.Remove(freeTextFormula.Length - strOperator.Length,
                                                                 strOperator.Length);
                    }

                    wordsTable = GetNewWordsDataTable();

                    for (int i = 0; i < wordsCount; i++)
                    {
                        DataRow row = FreeTextWordsIDs.Rows[i];
                        int id = (int)row["iID"];
                        string text = row["nvcText"].ToString();
                        wordsTable = AddWordsDataRow(wordsTable, (int)ItemInfoType.FreeText, text, id, iCertainty);

                    }

                    FilterCriteriaData textWordsCriteriaData =
                        FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.TextWordsComplexType,
                                                                        (int)
                                                                        FilterType.WordSpottingInteractionFilter);

                    textWordsCriteriaData.TextWordsCriteriaData.Formula = freeTextFormula;
                    textWordsCriteriaData.TextWordsCriteriaData.ElementsConditionData = wordsTable;

                    filterXML = textWordsCriteriaData.TextWordsCriteriaData.InnerXml;
                }
            }

            return filterXML;
        }

        private DataTable AddWordsDataRow(DataTable wordsTable, int itemType, string text, int wordId, int iCertainty)
        {
            DataRow wordRow = wordsTable.NewRow();

            wordRow["iType"] = itemType;
            wordRow["nvcText"] = text;
            wordRow["iID"] = wordId;
            wordRow["nvcCertainty"] = iCertainty;
            wordRow["nvcCertaintyOperator"] = LogicOperator.GreatOrEqual;
            wordRow["nvcCertaintyText"] = DBNull.Value.ToString();
            wordRow["PosFromStart"] = DBNull.Value.ToString();
            wordRow["nvcPosFromStartText"] = DBNull.Value.ToString();
            wordRow["PosFromEnd"] = DBNull.Value.ToString();
            wordRow["nvcPosFromEndText"] = DBNull.Value.ToString();
            wordRow["Count"] = DBNull.Value.ToString();
            wordRow["nvcCountText"] = DBNull.Value.ToString();
            wordRow["iParticipantId"] = DBNull.Value.ToString();
            wordRow["bIsSearchSubject"] = DBNull.Value.ToString();
            wordRow["bIsSearchBody"] = DBNull.Value.ToString();
            wordRow["bIsSearchStem"] = DBNull.Value.ToString();
            wordRow["bIsGolden"] = DBNull.Value.ToString();
            wordsTable.Rows.Add(wordRow);

            return wordsTable;
        }

        private DataTable GetNewWordsDataTable()
        {
            DataTable wordsTable = new DataTable();
            wordsTable.Columns.Add("iType", typeof(int));
            wordsTable.Columns.Add("nvcText", typeof(string));
            wordsTable.Columns.Add("iID", typeof(int));
            wordsTable.Columns.Add("nvcCertainty", typeof(string));
            wordsTable.Columns.Add("nvcCertaintyOperator", typeof(string));
            wordsTable.Columns.Add("nvcCertaintyText", typeof(string));
            wordsTable.Columns.Add("PosFromStart");
            wordsTable.Columns.Add("nvcPosFromStartText");
            wordsTable.Columns.Add("PosFromEnd");
            wordsTable.Columns.Add("nvcPosFromEndText");
            wordsTable.Columns.Add("Count");
            wordsTable.Columns.Add("nvcCountText");
            wordsTable.Columns.Add("iParticipantId");
            wordsTable.Columns.Add("bIsSearchSubject");
            wordsTable.Columns.Add("bIsSearchBody");
            wordsTable.Columns.Add("bIsSearchStem");
            wordsTable.Columns.Add("bIsGolden");
            return wordsTable;
        }

        protected void PlayCalls(LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode querySearchMode, bool bPlaySoundOnly)
        {
            if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.SaveEmailInteractions))
                InteractionsViewerFacade.HaveSavePrivilege = false;

            int[] taskIDs = ExtractTaskID();

            if (taskIDs[0] <= 0)
            {
                string formula = GetSearchTextFormula();

                if (!String.IsNullOrEmpty(formula)) // formula
                {
                    InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, formula, LoginUser, SystemAdminServerUrl, CAFilterData, bPlaySoundOnly);
                }
                else
                {
                    InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, LoginUser, SystemAdminServerUrl, CAFilterData, bPlaySoundOnly);
                }
            }
            else // catgeory id
            {
                InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, taskIDs, LoginUser, SystemAdminServerUrl, CAFilterData, bPlaySoundOnly);
            }
        }

        protected void PlayCalls(LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode querySearchMode)
        {
            if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.SaveEmailInteractions))
                InteractionsViewerFacade.HaveSavePrivilege = false;

            int[] taskIDs = ExtractTaskID();

            if (taskIDs[0] <= 0)
            {
                string formula = GetSearchTextFormula();

                if (!String.IsNullOrEmpty(formula)) // formula
                {
                    InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, formula, LoginUser, SystemAdminServerUrl, CAFilterData);
                }
                else
                {
                    InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, LoginUser, SystemAdminServerUrl, CAFilterData);
                }
            }
            else // catgeory id
            {
                InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, taskIDs, LoginUser, SystemAdminServerUrl, CAFilterData);
            }
        }
        
        /// <summary>
        /// Play interaction with the given task data.
        /// Was created to support playing from categories tab.
        /// </summary>
        /// <param name="callData">interaction id</param>
        /// <param name="querySearchMode">search mode</param>
        /// <param name="taskIDs">Task/Category ID</param>
        protected void PlayCalls(LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode querySearchMode, int[] taskIDs)
        {
            if (!InteractionQueryContainer.PlayerPrivileges.Contains(PlayerPrivilegeId.SaveEmailInteractions))
                InteractionsViewerFacade.HaveSavePrivilege = false;

            WordsGroupsData[] wordsArray    = null;
            CAFilterData caFilterData       = new CAFilterData();

            try
            {
                // Build CAFilterData for given task ID.
                ICommonInteractionEntityOperationsSystem entityOperationsSystem = 
                    (ICommonInteractionEntityOperationsSystem)QueryFacadeFactory.GetEntityOperationSystem(Token, OutputType.Interaction);

                foreach (int taskID in taskIDs)
                {
                    wordsArray = entityOperationsSystem.GetWordsGroupsOfInvestigation(taskID);
                    if (wordsArray != null)
                    {
                        foreach (WordsGroupsData word in wordsArray)
                        {
                            if (word.type == ExpressionType.Word)
                            {
                                caFilterData.tblFilter.AddtblFilterRow((int)enumCAFilterTypes.WORD, word.expression_id, word.certainty);
                            }
                            else if (word.type == ExpressionType.Group)
                            {
                                caFilterData.tblFilter.AddtblFilterRow((int)enumCAFilterTypes.WORD_GROUP, word.expression_id, word.certainty);
                            }
                        }
                    }
                }

                // Play interaction with task data
                InteractionsViewerFacade.ViewInteractions(callData, querySearchMode, taskIDs, LoginUser, SystemAdminServerUrl, caFilterData);
            }
            catch (Exception e)
            {
                HandleException(e);
            }
        }

        protected void SendCalls(LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode querySearchMode)
        {
            PerformOperation(PlaybackOperation.SendEmail, callData, querySearchMode, false);
        }

        protected void PreviewCalls(LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode querySearchMode)
        {
            PerformOperation(PlaybackOperation.Play, callData, querySearchMode, true);
        }

        private void RetrieveCalls(LongIdWithSiteAndServerAndUser[] callData, QuerySearchMode _searchMode)
        {
            PerformOperation(PlaybackOperation.Retrieve, callData, _searchMode, false);
        }

        #endregion

        #region Coaching & Clipping
        private bool CreateCoachingPackageFromPreviewPane()
        {
            IViewer coachForm = ExternalViewer.GetViewer(ViewerType.Coaching);
            if (coachForm == null)
            {
                string msg = BaseResources.GetString("CANT_RETRIEVE_COACHING_VIEWER");
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                return true;
            }
            LongIdWithSiteAndServer[] calls = callInformation.GetSelectedElements();
            bool res = false;
            CoachingPackageParameters coachingParams;
            if (calls.Length > 0)
            {
                if (m_searchMode == QuerySearchMode.Segments)
                {
                    coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithAttachments, calls, AttachmentType.Contact);
                    res = coachForm.Init(coachingParams);
                }
                else
                {
                    coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithAttachments, calls, AttachmentType.Interaction);
                    res = coachForm.Init(coachingParams);
                }
            }
            else
            {
                coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackage);
                res = coachForm.Init(coachingParams);
            }

            Cursor.Current = Cursors.Default;
            if (res)
            {
                coachForm.ShowViewer();
            }
            return res;
        }

        private void btncreatePackage_Click(object sender, EventArgs e)
        {
            try
            {
                Application.DoEvents();
                Cursor.Current = Cursors.WaitCursor;

                if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                {
                    // if action from preview succeeded the return
                    // else plat the selected interaction from the main grid
                    if (CreateCoachingPackageFromPreviewPane())
                        return;
                }

                IViewer coachForm = ExternalViewer.GetViewer(ViewerType.Coaching);
                if (coachForm == null)
                {
                    string msg = BaseResources.GetString("CANT_RETRIEVE_COACHING_VIEWER");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    return;
                }

                LongIdWithSiteAndServer[] calls = GetLongSelectedElements();
                bool res = false;
                if (calls.Length > 0)
                {
                    CoachingPackageParameters coachingParams;
                    if (m_searchMode == QuerySearchMode.Segments)
                    {
                        coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithAttachments, calls, AttachmentType.Interaction);
                        res = coachForm.Init(coachingParams);
                    }
                    else
                    {
                        coachingParams = new CoachingPackageParameters(CoachingPackageParameterTypes.NewPackageWithAttachments, calls, AttachmentType.Contact);
                        res = coachForm.Init(coachingParams);
                    }
                }
                else
                    noAttachmentCoachingMsg();

                if (res)
                    coachForm.ShowViewer();
            }
            catch (Exception ex)
            {
                MessageWriter.WriteError("Failed to Create Package ", ex);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private bool CreateClipFromPreviewPane()
        {
            IViewer clipRecorderViewer = ExternalViewer.GetViewer(ViewerType.Clip);
            ClipRecordingBoundResources boundResources = new ClipRecordingBoundResources();
            LongIdWithSiteAndServerAndUser[] calls = callInformation.GetSelectedElementsWithUser();
            if (calls.Length > 0)
            {
                if (m_searchMode == QuerySearchMode.Segments)
                {
                    boundResources.boundContacts = calls;
                }
                else
                {
                    boundResources.boundInteractions = calls;
                }

                try
                {
                    ClipRecorderParameters param = new ClipRecorderParameters(ClipRecorderParameterTypes.Init, LoginToken, SystemAdminServerUrl, boundResources);
                    clipRecorderViewer.Init(param);
                }
                catch (Exception ex)
                {
                    HandleException(ex, m_queryParameters.ApplicationName, InteractionQueryContainer.InteractionResources.GetString("FAILED_TO_CLIP"), ErrorTypePicture.Exclemenation);
                }
            }
            else
            {
                return false;
            }
            return true;
        }
        private void btnCreateClip_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                try
                {
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if action from preview succeeded the return
                        // else plat the selected interaction from the main grid
                        if (CreateClipFromPreviewPane())
                            return;
                    }
                    IViewer clipRecorderViewer = ExternalViewer.GetViewer(ViewerType.Clip);
                    ClipRecordingBoundResources boundResources = new ClipRecordingBoundResources();
                    LongIdWithSiteAndServerAndUser[] calls = GetSelectedElementsWithUser();
                    if (calls.Length > 0)
                    {
                        if (m_searchMode == QuerySearchMode.Segments)
                        {
                            boundResources.boundInteractions = calls;
                        }
                        else
                        {
                            boundResources.boundContacts = calls;
                        }

                        try
                        {
                            ClipRecorderParameters param = new ClipRecorderParameters(ClipRecorderParameterTypes.Init, LoginToken, SystemAdminServerUrl, boundResources);
                            clipRecorderViewer.Init(param);
                        }
                        catch (Exception ex)
                        {
                            HandleException(ex, m_queryParameters.ApplicationName, InteractionQueryContainer.InteractionResources.GetString("FAILED_TO_CLIP"), ErrorTypePicture.Exclemenation);
                        }
                    }
                    else
                    {
                        String msg = InteractionQueryContainer.InteractionResources.GetString("NO_ATTACHMENT_TO_CLIP");
                        string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("NO_ATTACHMENT_TO_CLIP_SUGGESTED_OPTION") };
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InsufficientData, msg, suggestedActions, null, null, this, -1);
                    }
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        private bool MarkAsQMFromPreviewPane()
        {
            try
            {
                LongIdWithSiteAndServer[] elements = callInformation.GetSelectedElements();
                if (elements == null || elements.Length == 0) return false;
                IInteractionEntityOperationsSystem entityOperationsSystem = null;
                try
                {
                    // Get the entities operations facade
                    entityOperationsSystem = (IInteractionEntityOperationsSystem)QueryFacadeFactory.GetEntityOperationSystem(Token, OutputType.Interaction);
                }
                catch (Exception ex)
                {
                    HandleException(ex, m_queryParameters.ApplicationName, BaseResources.GetString("CONNECTION_TO_SERVER_WAS_LOST"), ErrorTypePicture.Error);
                    return true;
                }

                UpdateCommandData data;
                if (m_searchMode == QuerySearchMode.Segments)
                    data = new UpdateCommandData(OutputType.Contact, elements, CALL_INTERACTION_QA_COLUMN, "1");
                else
                    data = new UpdateCommandData(OutputType.Interaction, elements, SEGMENT_INTERACTION_QA_COLUMN, "1");

                Cursor.Current = Cursors.WaitCursor;
                UpdateResultsData result = entityOperationsSystem.Update(data);
                Cursor.Current = Cursors.Default;
                if (result.NumOfUpdatedRows == elements.Length)
                {
                    if (m_searchMode == QuerySearchMode.Segments)
                        callInformation.UpdateSelectedRowsColumn(CALL_INTERACTION_QA_COLUMN, true);
                    else
                        callInformation.UpdateSelectedRowsColumn(SEGMENT_INTERACTION_QA_COLUMN, true);
                }
                else
                {
                    String msg = InteractionQueryContainer.InteractionResources.GetString("FAILED_TO_UPDATE");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                }
                return true;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void btnMarkAsQM_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeWeb())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused &&
                        callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if action from preview succeeded the return
                        // else plat the selected interaction from the main grid
                        if (MarkAsQMFromPreviewPane())
                            return;
                    }

                    LongIdWithSiteAndServer[] elements = GetLongSelectedElements();
                    if (elements == null || elements.Length == 0) return;
                    IInteractionEntityOperationsSystem entityOperationsSystem = null;
                    try
                    {
                        // Get the entities operations facade
                        entityOperationsSystem =
                            (IInteractionEntityOperationsSystem)
                            QueryFacadeFactory.GetEntityOperationSystem(Token, OutputType.Interaction);
                    }
                    catch (Exception ex)
                    {
                        HandleException(ex, m_queryParameters.ApplicationName,
                                        BaseResources.GetString("CONNECTION_TO_SERVER_WAS_LOST"), ErrorTypePicture.Error);
                        return;
                    }

                    UpdateCommandData data;
                    if (m_searchMode == QuerySearchMode.Segments)
                        data = new UpdateCommandData(OutputType.Interaction, elements, SEGMENT_INTERACTION_QA_COLUMN,
                                                     "1");
                    else
                        data = new UpdateCommandData(OutputType.Contact, elements, CALL_INTERACTION_QA_COLUMN, "1");

                    UpdateResultsData result = entityOperationsSystem.Update(data);

                    if (result.NumOfUpdatedRows == elements.Length)
                    {
                        if (m_searchMode == QuerySearchMode.Segments)
                            UpdateSelectedRowsColumn(SEGMENT_INTERACTION_QA_COLUMN, true);
                        else
                            UpdateSelectedRowsColumn(CALL_INTERACTION_QA_COLUMN, true);
                    }
                    else
                    {
                        String msg = InteractionQueryContainer.InteractionResources.GetString("FAILED_TO_UPDATE");
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    }
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_NOT_FOR_WEB"), null, this, -1);
        }
        #endregion

        #region Feedback

        private bool ViewFeedbackFromPreviewPane()
        {
            try
            {

                LongIdWithSiteAndServer[] callData = callInformation.GetSelectedElements();

                // Check if there is any row selected
                if (callData.Length == 0)
                    return false;

                if (m_searchMode == QuerySearchMode.CompleteCall)
                    ViewFeedback(callData, QuerySearchMode.Segments);
                else
                    ViewFeedback(callData, QuerySearchMode.CompleteCall);
                return true;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        protected virtual void btnViewFeedback_Click(object sender, EventArgs e)
        {
            if (!doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if action from preview succeeded the return
                        // else plat the selected interaction from the main grid
                        if (ViewFeedbackFromPreviewPane())
                            return;
                    }
                    // Get the selected rows
                    LongIdWithSiteAndServer[] elementsData;
                    try
                    {
                        elementsData = GetLongSelectedElements();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }

                    // Check if there is any row selected
                    if (elementsData.Length == 0)
                        return;

                    bool hasPrivilege = InteractionQueryContainer.InteractionPrivileges.Contains(NBAPrivilegeId.ViewFeedbackDetails);
                    if (hasPrivilege)
                    {
                        ViewFeedback(elementsData, m_searchMode);
                    }
                    else
                    {
                        String msg = InteractionQueryContainer.InteractionResources.GetString("NO_PRIVILEGE_TO_VIEW_FEEDBACK");
                        string[] suggestedActions = { InteractionQueryContainer.InteractionResources.GetString("CONTACT_YOUR_ADMINISTRATOR") };
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InsufficientPrivileges, msg, suggestedActions, null, null, this, -1);
                    }
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VOICE"), null, this, -1);
        }

        private void ViewFeedback(LongIdWithSiteAndServer[] callData, QuerySearchMode querySearchMode)
        {
            IFeedbackQueryExecuterSystem queryExecuterSystem = null;
            try
            {
                // Get the query executer facade
                queryExecuterSystem = (IFeedbackQueryExecuterSystem)QueryFacadeFactory.GetQueryExecuterSystem(Token, OutputType.Feedback);
            }
            catch (Exception ex)
            {
                HandleException(ex);
                return;
            }

            try
            {
                bool nifViewerFailed = false;
                bool surveryDataMissing = false;

                // Open all selected NIFs
                for (int i = 0; i < callData.Length; i++)
                {
                    IViewer nifForm = ExternalViewer.GetViewer(ViewerType.NifViewer);

                    if (nifForm != null)
                    {
                        // Receive data for the viewer
                        LongIdWithSiteAndServer siteAndServre = callData[i];
                        DataSet surveyResultsData = queryExecuterSystem.GetFeedbackDataFromCallData(querySearchMode, siteAndServre);

                        if (surveyResultsData == null || surveyResultsData.Tables.Count == 0 || surveyResultsData.Tables[0].Rows.Count < 1)
                        {
                            surveryDataMissing = true;
                            continue;
                        }

                        NifViewerData data = new NifViewerData(surveyResultsData, caFilterData, siteAndServre);
                        if (nifForm.Init(data))
                        {
                            nifForm.ShowViewer();
                        }
                    }
                    else
                    {
                        nifViewerFailed = true;
                    }
                }

                // If we had error retrieving the NifViewer, we display error message.
                // In general, the 'ExternalViewer.GetViewer' method should not return null
                // unless dynamic loading of the vieer (using reflection) faild.
                if (nifViewerFailed == true)
                {
                    string msg = InteractionQueryContainer.InteractionResources.GetString("CANT_RETRIEVE_FEEDBACK_VIEWER");
                    StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError, msg, null, this, -1);
                    return;
                }

                // In case at least one Feedback couldn't load properly. It may happen in case 
                // some of the selected calls do not have Feedbacks.
                if (surveryDataMissing == true)
                {
                    String msg = InteractionQueryContainer.InteractionResources.GetString("CANT_PERFORM_VIEW_FEEDBACK");
                    StyledMessageBoxEx.ShowInfo(StyledMessageBoxEx.MessageCategory.Information, msg, this);
                }
            }
            catch (Exception ex)
            {
                HandleException(ex);
            }
        }
        #endregion

        #region Fraud Prevention Alert

        private void menuItemSendManualAlert_Click(object sender, EventArgs e)
        {
            //data we need to collect.
            DateTime segmentStartTime;
            long segmentID;
            int segmentSiteID;
            long duration;
            string customerID;

            //alerts to audit trail.
            Dictionary<long, int> alertsToAuditTrail = new Dictionary<long, int>();

            //alerts to RCM
            List<AFANotificationDetails> nsAlerts = new List<AFANotificationDetails>();

            //interactions which should be marked as suspicious
            DataSet dataSet = new DataSet();
            DataTable dataTable = PrepareDataSetForSC(dataSet);

            // Get the selected rows
            LongIdWithSiteAndServer[] elementsData;
            try
            {
                elementsData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }
            // Check if there is any row selected
            if (elementsData.Length == 0)
                return;

            //checking if multiple selction is not above the defined max.
            if (elementsData.Length > MAX_INTERACTIONS_PER_REQUEST)
            {
                string msg = InteractionQueryContainer.InteractionResources.GetString("MAX_INTERACTIONS_ERROR");
                string[] suggested = { InteractionQueryContainer.InteractionResources.GetString("MAX_INTERACTIONS_ERROR_SUG") };
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.InvalidData, msg, suggested, null, null,
                                        this, -1);
                return;
            }

            // Calling the NBA for row's information.
            var queryResults = GetSelectedRowsInformation(elementsData);

            //check if there is any result
            if (queryResults == null || queryResults.Tables[0].Rows.Count == 0)
            {
                MessageWriter.WriteError("menuItemSendManualAlert_Click - failed to get information regarding the selected interactions");

            }
            else
            {
                //running on the data we got from the query engine.
                foreach (DataRow row in queryResults.Tables[0].Rows)
                {
                   
                    segmentID = long.Parse(row[columnsDetails.NameToAlias[INTERACTIONXX_INTERACTION_ID_COLUMN].ToString()].ToString());
                    segmentSiteID = int.Parse(row[SITE_ID_COLUMN_NAME].ToString());
                    segmentStartTime = DateTime.Parse(row[columnsDetails.ConvertToAlias(START_TIME_COLUMN_SEGMENT)].ToString()).ToUniversalTime();
                    duration = long.Parse(row[columnsDetails.ConvertToAlias(DURATION_COLUMN_SEGMENT)].ToString());
                    customerID = row[columnsDetails.ConvertToAlias(CUSTOMER_ID_COLUMN)].ToString();


                    //Populating AFA alert detailes
                    FillAlertDetailes(nsAlerts, segmentSiteID, duration, segmentID, segmentStartTime, customerID);

                    //Populating suspicious interactions detailes
                    FillSuspiciousInteractionsDetailes(dataTable, segmentStartTime, segmentID, customerID, segmentSiteID);

                    //Populating information that should be sent to audit trail.
                    alertsToAuditTrail.Add(segmentID, segmentSiteID);
                }

                try
                {
                    //marking interactions as suspicious.                                              
                    IAFAFraudSuspiciousInteractionStatus m_AfaInterface = TimeResolver.Instance.GetResource(typeof(IAFAFraudSuspiciousInteractionStatus), ResourceType.AASearchController) as IAFAFraudSuspiciousInteractionStatus;
                    m_AfaInterface.InsertNewSuspeciousInteractions(dataSet);
                }
                catch (Exception exception)
                {
                    MessageWriter.WriteError("Failed to mark interactions as suspicious, info {0}", exception);
                    throw;
                }

                try
                {
                    //Sending alert to RCM by NS.
                    INotificationClient client = (INotificationClient)TimeResolver.Instance.GetResource(typeof(INotificationClient), ResourceType.NotificationService, false);
                    client.SendNotifications(nsAlerts.ToArray());
                }
                catch (Exception exception)
                {
                    MessageWriter.WriteError("Failed in sending alerts to NS, RCM will not be notified!. info {0}", exception);
                    throw;
                }

                try
                {
                    //writing message to the audit trail.
                    SendFraudPreventionAuditTrailMessages(alertsToAuditTrail);
                }
                catch (Exception exception)
                {
                    MessageWriter.WriteError("Failed in sending fraud prevention audit trail message. info {0}", exception);
                    return;
                }

                ShowAFASentMessageBoxAlert(elementsData);
            }
        }

        private void ShowAFASentMessageBoxAlert(LongIdWithSiteAndServer[] elementsData)
        {
            String msg;
            if (elementsData.Length == 1)
            {
                msg = InteractionQueryContainer.InteractionResources.GetString("FRAUD_PREVENTION_SENT_ALERT");
            }
            else
            {
                msg = InteractionQueryContainer.InteractionResources.GetString("FRAUD_PREVENTION_SENT_ALERTS");
            }
            StyledMessageBoxEx.ShowInfo(StyledMessageBoxEx.MessageCategory.Information, msg, this);
        }

        private bool DoesSelectedInteractionsContainsEnrollmentsActions()
        {                                             
            // Check if there is any rows
            if (GridView.SelectedRowsCount > 0)
            {
                foreach (int i in GridView.GetSelectedRows())
                {                        
                    try
                    {
                        string columnValue = GridView.GetDataRow(i)[InteractionResources.ENROLLMENT_STATUS_COLUMN].ToString();

                        if (columnValue != InteractionResources.FRAUD_STAUS_NAME &&
                            columnValue != InteractionResources.BAD_ANI_STATUS_NAME)
                        {
                            return false;
                        }
                    }
                    catch (Exception e)
                    {                            
                        return false;
                    }                      
                }

                return true; 
            }

            return false;
        }

        private DataTable PrepareDataSetForSC(DataSet dataSet)
        {
            //data we need for the serach controller.
            DataTable dataTable = new DataTable(SC_DATASET_NAME);
            dataTable.Columns.Add(SC_DATATABLE_INTERACTION_ID, typeof(long));
            dataTable.Columns.Add(SC_DATATABLE_FRAUDSTER_ID, typeof(string));
            dataTable.Columns.Add(SC_DATATABLE_CUSTOMER_ID, typeof(string));
            dataTable.Columns.Add(SC_DATATABLE_SCORE, typeof(int));
            dataTable.Columns.Add(SC_DATATABLE_INTERACTION_SET_NUMBER, typeof(string));
            dataTable.Columns.Add(SC_DATATABLE_CONTACT_GMT_START_TIME, typeof(DateTime));
            dataTable.Columns.Add(SC_DATATABLE_SITE_ID, typeof(int));
            dataSet.Tables.Add(dataTable);

            return dataTable;
        }

        private void SendFraudPreventionAuditTrailMessages(Dictionary<long, int> alerts)
        {
            //audit trail interface
            IGeneralLayoutSystem layoutSystem = (IGeneralLayoutSystem)QueryFacadeFactory.GetGeneralLayoutSystem(Token);

            foreach (long segmentID in alerts.Keys)
            {
                int siteId = alerts[segmentID];
                layoutSystem.WriteFraudPreventionAuditTrailMessage(Token, GetLoginUser(), siteId, segmentID);
            }
        }

        private DataSet GetSelectedRowsInformation(LongIdWithSiteAndServer[] elementsData)
        {
            DataSet queryResults;

            //requested columns
            var columns = new[]
                              {
                                  INTERACTIONXX_INTERACTION_ID_COLUMN, SITE_ID, START_TIME_COLUMN_SEGMENT, 
                                  DURATION_COLUMN_SEGMENT,CUSTOMER_ID_COLUMN
                              };
            //create criteria
            CriteriaData criteria = new CriteriaData(OutputType.Interaction)
            {
                SearchMode = QuerySearchMode.Segments.ToString(),
                TopMaxResults = 1500,
                RequestedColumn = columns
            };
            criteria.AddCriteriaTag();

            FilterCriteriaData knownElementsFilter =
                FilterCriteriaDataFactory.GetFilterCriteriaData(FilterCategory.KnownElementsType,
                                                                (int)FilterType.InteractionKnownElements);
            knownElementsFilter.KnownElementsFilterData.LongKnownElementsList = elementsData;

            criteria.UpdateFilter(knownElementsFilter);

            IQueryExecuterSystem queryExecuterSystem = GetQueryExecuterSystem();

            try
            {
                queryResults = queryExecuterSystem.RunCriteria(criteria.InnerXml, RemotingQueryTypes.AccordingToCriteria);
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError("Error occured while trying to get information from selected rows. info:{0}", exception);
                throw;
            }
            return queryResults;
        }

        private void FillSuspiciousInteractionsDetailes(DataTable dataTable, DateTime segmentStartTime, long segmentID, string customerID, int segmentSiteID)
        {
            DataRow newDataRow = dataTable.NewRow();
            newDataRow[SC_DATATABLE_INTERACTION_ID] = segmentID;
            newDataRow[SC_DATATABLE_FRAUDSTER_ID] = UKNOWN_CUSTOMER_ID;
            newDataRow[SC_DATATABLE_CUSTOMER_ID] = String.IsNullOrEmpty(customerID) ? string.Empty : customerID;
            newDataRow[SC_DATATABLE_SCORE] = -101;
            newDataRow[SC_DATATABLE_INTERACTION_SET_NUMBER] = string.Empty;
            newDataRow[SC_DATATABLE_CONTACT_GMT_START_TIME] = segmentStartTime;
            newDataRow[SC_DATATABLE_SITE_ID] = segmentSiteID;
            dataTable.Rows.Add(newDataRow);
        }

        private void FillAlertDetailes(List<AFANotificationDetails> nsAlerts, int segmentSiteID, long duration, long segmentID,
                                              DateTime segmentStartTime, string customerID)
        {
            nsAlerts.Add(new AFANotificationDetails(NotificationType.NBA,
                                                    NotificationSeverity.Critical,
                                                    AFA_ALERT_TITLE,
                                                    new AFAContent(segmentStartTime, segmentID, segmentSiteID, duration)
                                                    {
                                                        FraudsterID = UKNOWN_CUSTOMER_ID,
                                                        MatchingScores = -101,
                                                        CustomerID = String.IsNullOrEmpty(customerID) ? string.Empty : customerID
                                                    },
                                                    new NotificationSubject(ResourceType.NotificationService, 0),
                                                    new NotificationTarget[]
                                                    {
                                                        new NotificationTarget(NotificationAction.AFA,
                                                                               TargetTypeEnum.Actimize, 0),
                                                    }
                             ));
        }
        #endregion

        #region Enrollment Status Handler

        private void menuItemSendInteractionsBackToEnrollment_Click(object sender, EventArgs e)
        {
            //alerts to audit trail.
            Dictionary<long, int> alertsToAuditTrail = new Dictionary<long, int>();

            // Get the selected rows
            LongIdWithSiteAndServer[] elementsData;
            try
            {
                elementsData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            try
            {
                //Ask the user if he sure that he want's to do that
                if(StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Confirmation,
                    InteractionResources.ARE_YOU_SURE_REJECT_ENROLLMENT_STATUS,
                    null,
                    this,
                    -1) == DialogResult.Yes)
                {
                    //Return Interactions Back To Enrollment                                
                    IServiceFacadeProvider m_EnrollmentServiceProxy = TimeResolver.Instance.GetResourceProxy<IServiceFacadeProvider>(new ResolverArgs(ResourceType.AuthenticationManager));
                    if (m_EnrollmentServiceProxy.RejectInteractionsEnrollmentStatusOnMultiSite(WorkAreaBase.LoginToken, elementsData))
                    {
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information,
                            InteractionResources.REJECT_ENROLLMENT_STATUS_SUCCEED,
                            null,
                            this,
                            -1);

                        //Refreshing the NBA query for updated fraud interactions, in case data been changed
                        RunQuery(m_criteriaData, m_queryName);
                    }
                    else
                    {
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError,
                        InteractionResources.REJECT_ENROLLMENT_STATUS_FAILED,
                        null,
                        this,
                        -1);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError(InteractionResources.ERROR_CHANGE_ENROLLMENT_STATUS, exception);
                throw;
            }

            try
            {
                //writing message to the audit trail.
                SendEnrollmentAuditTrailMessages(elementsData, AuditTrailMessageType.RejecteEnrollmentStatus);
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError("Failed in sending back to enrollment manually audit trail message. info {0}", exception);
                return;
            }
        }

        private void menuItemConfirmInteractionsEnrollmentStatus_Click(object sender, EventArgs e)
        {
            //alerts to audit trail.
            Dictionary<long, int> alertsToAuditTrail = new Dictionary<long, int>();

            // Get the selected rows
            LongIdWithSiteAndServer[] elementsData;
            try
            {
                elementsData = GetLongSelectedElements();
            }
            catch (QueryPrivilegeException)
            {
                return;
            }

            try
            {
                //Ask the user if he sure that he want's to do that
                if (StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Confirmation,
                    InteractionResources.ARE_YOU_SURE_CONFIRM_ENROLLMENT_STATUS,
                    null,
                    this,
                    -1) == DialogResult.Yes)
                {
                    //Return Interactions Back To Enrollment                                
                    IServiceFacadeProvider m_EnrollmentServiceProxy = TimeResolver.Instance.GetResourceProxy<IServiceFacadeProvider>(new ResolverArgs(ResourceType.AuthenticationManager));
                    if (m_EnrollmentServiceProxy.ConfirmInteractionsEnrollmentStatusOnMultiSite(WorkAreaBase.LoginToken, elementsData))
                    {
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information,
                            InteractionResources.CONFIRM_ENROLLMENT_STATUS_SUCCEED,
                            null,
                            this,
                            -1);

                        //Refreshing the NBA query for updated fraud interactions, in case data been changed
                        RunQuery(m_criteriaData, m_queryName);
                    }
                    else
                    {
                        StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.SystemError,
                        InteractionResources.CONFIRM_ENROLLMENT_STATUS_FAILED,
                        null,
                        this,
                        -1);
                    }
                }
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError(InteractionResources.ERROR_CHANGE_ENROLLMENT_STATUS, exception);
                throw;
            }

            try
            {
                //writing message to the audit trail.
                SendEnrollmentAuditTrailMessages(elementsData, AuditTrailMessageType.ConfirmEnrollmentStatus);
            }
            catch (Exception exception)
            {
                MessageWriter.WriteError("Failed in sending confirmation enrollment status audit trail message. info {0}", exception);
            }
        }

        private void SendEnrollmentAuditTrailMessages(LongIdWithSiteAndServer[] alerts, AuditTrailMessageType auditTrailMessageType)
        {
            //audit trail interface
            IGeneralLayoutSystem layoutSystem = (IGeneralLayoutSystem)QueryFacadeFactory.GetGeneralLayoutSystem(Token);

            try
            {
                layoutSystem.WriteEnrollmentAuditTrailMessage(Token, auditTrailMessageType, alerts);
            }
            catch (Exception ex)
            {
                MessageWriter.WriteError("Exception occured while trying to send enrollment audit trails. info {0}", ex);
            }                       
        }

        private bool DoesEnrollmentActionShouldAppear()
        {
            if (GridView.Columns.ColumnByName(InteractionResources.GRID_ENROLLMENT_STATUS_COLUMN) != null
                && DoesSelectedInteractionsContainsEnrollmentsActions())
            {
                return true;
            }

            return false;
        }

        #endregion

        #region Sorting
        private void gridView2_EndSorting(object sender, EventArgs e)
        {
            rowForExtendedInfo = -1;
            HighlightSortedColumn();
        }

        #endregion

        #region Grid Focus

        private void gridView2_FocusedColumnChanged(object sender,
                DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventArgs e)
        {
            if (e.FocusedColumn == null)
                return;
            if (e.FocusedColumn.ColumnType.ToString() == "System.String")
            {
                e.FocusedColumn.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            }
            else
            {
                e.FocusedColumn.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            }

        }

        private void gridView2_FocusedRowChanged(object sender,
            DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {

        }

        #endregion
        #region Grid style
        private void gridView2_RowCellDefaultAlignment(object sender, DevExpress.XtraGrid.Views.Base.RowCellAlignmentEventArgs e)
        {
            if (e.Column.ColumnType == Type.GetType("System.String"))
            {
                e.HorzAlignment = HorzAlignment.Near;
            }
            else
            {
                e.HorzAlignment = HorzAlignment.Center;
            }
        }
        #endregion // Entity Operation

        #region Dispose
        /// <summary>
        /// Clean up any BaseResources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    toolTip1.RemoveAll();
                    components.Dispose();
                }
                if (previewTimer != null)
                {
                    previewTimer.Stop();
                }
            }
            base.Dispose(disposing);
        }
        #endregion // Dispose

        #region Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InteractionResults));
            this.btnEvaluateAgentChart = new NiceApplications.WinControls.StyledButton();
            this.btnPlayChart = new NiceApplications.WinControls.StyledButton();
            this.play = new NiceApplications.WinControls.StyledButton();
            this.analyze = new NiceApplications.WinControls.StyledButton();
            this.btnEvaluateAgent = new NiceApplications.WinControls.StyledButton();
            this.lblChartResults = new System.Windows.Forms.Label();
            this.btnRetrieve = new NiceApplications.WinControls.StyledButton();
            this.operationsMenu = new System.Windows.Forms.ContextMenu();
            this.menuItemPlay = new System.Windows.Forms.MenuItem();
            this.menuItemPlayVideoAsVoice = new System.Windows.Forms.MenuItem();
            this.menuItemPreview = new System.Windows.Forms.MenuItem();
            this.menuItemSeparator1 = new System.Windows.Forms.MenuItem();
            this.menuItemEvaluateAgent = new System.Windows.Forms.MenuItem();
            this.menuItemEvaluateCustomer = new System.Windows.Forms.MenuItem();
            this.menuItemCalibrate = new System.Windows.Forms.MenuItem();
            this.menuItemOpenEvaluation = new System.Windows.Forms.MenuItem();
            this.menuItemSeparator2 = new System.Windows.Forms.MenuItem();
            this.menuItemCreateCoaching = new System.Windows.Forms.MenuItem();
            this.menuItemCreateCoachingWithEmptyEvaluation = new System.Windows.Forms.MenuItem();
            this.menuItemCreateCoachingWithEmptyCalibration = new System.Windows.Forms.MenuItem();
            this.menuItemCreateClip = new System.Windows.Forms.MenuItem();
            this.menuItemSeparator3 = new System.Windows.Forms.MenuItem();
            this.menuItemCreateNPMCoaching = new System.Windows.Forms.MenuItem();
            this.menuItemSeparator7 = new System.Windows.Forms.MenuItem();
            this.menuItemUserFlag = new System.Windows.Forms.MenuItem();
            this.menuItemRemoveUserFlag = new System.Windows.Forms.MenuItem();
            this.menuItemUserRedFlag = new System.Windows.Forms.MenuItem();
            this.menuItemUserBlueFlag = new System.Windows.Forms.MenuItem();
            this.menuItemUserYellowFlag = new System.Windows.Forms.MenuItem();
            this.menuItemUserGreenFlag = new System.Windows.Forms.MenuItem();
            this.menuItemUserOrangeFlag = new System.Windows.Forms.MenuItem();
            this.menuItemUserPurpleFlag = new System.Windows.Forms.MenuItem();
            this.menuItemSetTaskFlag = new System.Windows.Forms.MenuItem();
            this.menuItemNotReviewed = new System.Windows.Forms.MenuItem();
            this.menuItemReviewed = new System.Windows.Forms.MenuItem();
            this.menuItemApproveForCategory = new System.Windows.Forms.MenuItem();
            this.menuItemFollowUp = new System.Windows.Forms.MenuItem();
            this.menuItemRemoveFromCategory = new System.Windows.Forms.MenuItem();
            this.menuItemBusinessData = new System.Windows.Forms.MenuItem();
            this.menuItemCustomerData = new System.Windows.Forms.MenuItem();
            this.menuItemAnalyze = new System.Windows.Forms.MenuItem();
            this.menuItemSttAnalyze = new System.Windows.Forms.MenuItem();
            this.menuItemSttTextViewer = new System.Windows.Forms.MenuItem();
            this.menuItemDCATrain = new System.Windows.Forms.MenuItem();
            this.menuItemPlayChain = new System.Windows.Forms.MenuItem();
            this.menuItemShowRelatedCalls = new System.Windows.Forms.MenuItem();
            this.menuItemCopyAppLauncherLink = new System.Windows.Forms.MenuItem();
            this.menuItemSeparator4 = new System.Windows.Forms.MenuItem();
            this.menuItemViewFeedback = new System.Windows.Forms.MenuItem();
            this.menuItemViewFizzback = new System.Windows.Forms.MenuItem();
            this.menuItemMarkAsQm = new System.Windows.Forms.MenuItem();
            this.menuItemSave = new System.Windows.Forms.MenuItem();
            this.menuItemSaveAs = new System.Windows.Forms.MenuItem();
            this.menuItemSendMail = new System.Windows.Forms.MenuItem();
            this.menuItemRequestPB = new System.Windows.Forms.MenuItem();
            this.menuItemRetrieve = new System.Windows.Forms.MenuItem();
            this.menuItemSeparator5 = new System.Windows.Forms.MenuItem();
            this.menuItemDeleteSavedItems = new System.Windows.Forms.MenuItem();
            this.menuItemExportInteractionId = new System.Windows.Forms.MenuItem();
            this.menuItemSeperator6 = new System.Windows.Forms.MenuItem();
            this.menuItemExtendRetention = new System.Windows.Forms.MenuItem();
            this.callInformation = new NiceApplications.NBAClient.InteractionQuery.GUIComponents.InteractionDetails();
            this.menuItemLitigationHold = new System.Windows.Forms.MenuItem();
            this.btncreatePackage = new NiceApplications.WinControls.StyledButton();
            this.btnCreateNPMPackage = new NiceApplications.WinControls.StyledButton();
            this.btnCreateClip = new NiceApplications.WinControls.StyledButton();
            this.btnMarkAsQM = new NiceApplications.WinControls.StyledButton();
            this.gridView2 = new NiceApplications.DevExpressControls.BaseGridView();
            this.segResults = new NiceApplications.DevExpressControls.BaseGridControl();
            this.btnEvaluateCustomer = new NiceApplications.WinControls.StyledButton();
            this.btnCalibrate = new NiceApplications.WinControls.StyledButton();
            this.btnOpenEvaluation = new NiceApplications.WinControls.StyledButton();
            this.btnViewFeedback = new NiceApplications.WinControls.StyledButton();
            this.btnViewFizzback = new NiceApplications.WinControls.StyledButton();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.btnBusinessData = new NiceApplications.WinControls.StyledButton();
            this.sttAnalyze = new NiceApplications.WinControls.StyledButton();
            this.previewSplitter = new System.Windows.Forms.Splitter();
            this.btnPreview = new NiceApplications.WinControls.StyledButton();
            this.btnRequestPB = new NiceApplications.WinControls.StyledButton();
            this.btnFindAudio = new NiceApplications.WinControls.StyledButton();
            this.btnExtendRetention = new NiceApplications.WinControls.StyledButton();
            this.btnViewRetentionRequests = new NiceApplications.WinControls.StyledButton();
            this.btnCustomerData = new NiceApplications.WinControls.StyledButton();
            this.styledSendManualAlert = new NiceApplications.WinControls.StyledButton();
            this.menuItemSendManualAlert = new System.Windows.Forms.MenuItem();
            this.menuItemSendInteractionsBackToEnrollment = new System.Windows.Forms.MenuItem();//Ziv
            this.menuItemConfirmInteractionsEnrollmentStatus = new System.Windows.Forms.MenuItem();//Ziv
            this.panelAdhoc.SuspendLayout();
            this.tableViewPanel.SuspendLayout();
            this.tableViewCommandPanel.SuspendLayout();
            this.graphViewPanel.SuspendLayout();
            this.tabsPanel.SuspendLayout();
            this.pnlChartSelection.SuspendLayout();
            this.pnlGraphCommand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.movementBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stoptBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.results)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageRepository)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            this.panelInformation.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.segResults)).BeginInit();
            this.SuspendLayout();
            // 
            // panelAdhoc
            // 
            resources.ApplyResources(this.panelAdhoc, "panelAdhoc");
            // 
            // textBoxFreeTextCertainty
            // 
            resources.ApplyResources(this.textBoxFreeTextCertainty, "textBoxFreeTextCertainty");
            // 
            // btnFreeTextSearch
            // 
            resources.ApplyResources(this.btnFreeTextSearch, "btnFreeTextSearch");
            this.toolTip1.SetToolTip(this.btnFreeTextSearch, resources.GetString("btnFreeTextSearch.ToolTip"));
            // 
            // textBoxFreeText
            // 
            resources.ApplyResources(this.textBoxFreeText, "textBoxFreeText");  
            // 
            // sharedImageList
            // 
            this.sharedImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("sharedImageList.ImageStream")));
            this.sharedImageList.Images.SetKeyName(0, "image_0 copy.bmp");
            this.sharedImageList.Images.SetKeyName(1, "image_1 copy.bmp");
            this.sharedImageList.Images.SetKeyName(2, "image_2 copy.bmp");
            this.sharedImageList.Images.SetKeyName(3, "image_3 copy.bmp");
            this.sharedImageList.Images.SetKeyName(4, "image_4 copy.bmp");
            this.sharedImageList.Images.SetKeyName(5, "image_5 copy.bmp");
            this.sharedImageList.Images.SetKeyName(6, "image_6 copy.bmp");
            this.sharedImageList.Images.SetKeyName(7, "image_7 copy.bmp");
            this.sharedImageList.Images.SetKeyName(8, "image_8 copy.bmp");
            this.sharedImageList.Images.SetKeyName(9, "image_9 copy.bmp");
            this.sharedImageList.Images.SetKeyName(10, "image_10 copy.bmp");
            this.sharedImageList.Images.SetKeyName(11, "image_11 copy.bmp");
            this.sharedImageList.Images.SetKeyName(12, "image_12 copy.bmp");
            this.sharedImageList.Images.SetKeyName(13, "image_13 copy.bmp");
            this.sharedImageList.Images.SetKeyName(14, "image_14 copy.bmp");
            this.sharedImageList.Images.SetKeyName(15, "image_15 copy.bmp");
            this.sharedImageList.Images.SetKeyName(16, "image_16 copy.bmp");
            this.sharedImageList.Images.SetKeyName(17, "image_17 copy.bmp");
            this.sharedImageList.Images.SetKeyName(18, "image_18 copy.bmp");
            this.sharedImageList.Images.SetKeyName(19, "image_19 copy.bmp");
            this.sharedImageList.Images.SetKeyName(20, "image_20 copy.bmp");
            this.sharedImageList.Images.SetKeyName(21, "image_21 copy.bmp");
            this.sharedImageList.Images.SetKeyName(22, "image_22 copy.bmp");
            this.sharedImageList.Images.SetKeyName(23, "image_23 copy.bmp");
            this.sharedImageList.Images.SetKeyName(24, "image_24 copy.bmp");
            this.sharedImageList.Images.SetKeyName(25, "image_25 copy.bmp");
            this.sharedImageList.Images.SetKeyName(26, "image_26 copy.bmp");
            this.sharedImageList.Images.SetKeyName(27, "image_27.bmp");
            this.sharedImageList.Images.SetKeyName(28, "image_28.bmp");
            this.sharedImageList.Images.SetKeyName(29, "archived.gif");
            this.sharedImageList.Images.SetKeyName(30, "not_archived.gif");
            this.sharedImageList.Images.SetKeyName(31, "archived_in_progress.gif");
            this.sharedImageList.Images.SetKeyName(32, "partially_archived.gif");
            this.sharedImageList.Images.SetKeyName(33, "square_but_safe.gif");
            this.sharedImageList.Images.SetKeyName(34, "square_but_safeEdit.gif");
            this.sharedImageList.Images.SetKeyName(35, "archive_deleted.gif");
            this.sharedImageList.Images.SetKeyName(36, "phone_15x21.gif");
            // 
            // imageListSOD
            // 
            this.imageListSOD.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListSOD.ImageStream")));
            this.imageListSOD.Images.SetKeyName(0, "Screen_Paused1.gif");
            this.imageListSOD.Images.SetKeyName(1, "Voice_Paused1.gif");
            this.imageListSOD.Images.SetKeyName(2, "SOD_Screen+Voice_Paused1.gif");
            // 
            // btnUpdateLH
            // 
            resources.ApplyResources(this.btnUpdateLH, "btnUpdateLH");
            this.toolTip1.SetToolTip(this.btnUpdateLH, resources.GetString("btnUpdateLH.ToolTip"));
            // 
            // btnLH
            // 
            resources.ApplyResources(this.btnLH, "btnLH");
            this.toolTip1.SetToolTip(this.btnLH, resources.GetString("btnLH.ToolTip"));
            // 
            // btnChartAbort
            // 
            resources.ApplyResources(this.btnChartAbort, "btnChartAbort");
            this.toolTip1.SetToolTip(this.btnChartAbort, resources.GetString("btnChartAbort.ToolTip"));
            this.btnChartAbort.Click += new System.EventHandler(this.btnChartAbort_Click);
            // 
            // tableView
            // 
            resources.ApplyResources(this.tableView, "tableView");
            // 
            // graphView
            // 
            resources.ApplyResources(this.graphView, "graphView");
            this.graphView.Click += new System.EventHandler(this.graphView_Click);
            // 
            // tableViewPanel
            // 
            this.tableViewPanel.Controls.Add(this.segResults);
            resources.ApplyResources(this.tableViewPanel, "tableViewPanel");
            this.tableViewPanel.Controls.SetChildIndex(this.panelInformation, 0);
            this.tableViewPanel.Controls.SetChildIndex(this.tableViewCommandPanel, 0);
            this.tableViewPanel.Controls.SetChildIndex(this.tableViewCommandPanelBottom, 0);
            this.tableViewPanel.Controls.SetChildIndex(this.segResults, 0);
            this.tableViewPanel.Controls.SetChildIndex(this.results, 0);
            // 
            // tableViewCommandPanel
            // 
            this.tableViewCommandPanel.Controls.Add(this.styledSendManualAlert);
            this.tableViewCommandPanel.Controls.Add(this.btnCustomerData);
            this.tableViewCommandPanel.Controls.Add(this.btnViewRetentionRequests);
            this.tableViewCommandPanel.Controls.Add(this.btnExtendRetention);
            this.tableViewCommandPanel.Controls.Add(this.btnFindAudio);
            this.tableViewCommandPanel.Controls.Add(this.btnRequestPB);
            this.tableViewCommandPanel.Controls.Add(this.btnPreview);
            this.tableViewCommandPanel.Controls.Add(this.sttAnalyze);
            this.tableViewCommandPanel.Controls.Add(this.btnBusinessData);
            this.tableViewCommandPanel.Controls.Add(this.btnViewFeedback);
            this.tableViewCommandPanel.Controls.Add(this.btnViewFizzback);
            this.tableViewCommandPanel.Controls.Add(this.btnCalibrate);
            this.tableViewCommandPanel.Controls.Add(this.btnOpenEvaluation);
            this.tableViewCommandPanel.Controls.Add(this.btnEvaluateCustomer);
            this.tableViewCommandPanel.Controls.Add(this.btnMarkAsQM);
            this.tableViewCommandPanel.Controls.Add(this.btncreatePackage);
            this.tableViewCommandPanel.Controls.Add(this.btnCreateNPMPackage);
            this.tableViewCommandPanel.Controls.Add(this.btnCreateClip);
            this.tableViewCommandPanel.Controls.Add(this.btnRetrieve);
            this.tableViewCommandPanel.Controls.Add(this.btnEvaluateAgent);
            this.tableViewCommandPanel.Controls.Add(this.analyze);
            this.tableViewCommandPanel.Controls.Add(this.play);
            resources.ApplyResources(this.tableViewCommandPanel, "tableViewCommandPanel");
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnUpdateLH, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnLH, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.resultsCount, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.groupBy, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.groupByLable, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.abort, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.play, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.analyze, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnEvaluateAgent, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnRetrieve, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.send, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.save, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnCreateClip, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btncreatePackage, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnCreateNPMPackage, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnMarkAsQM, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnEvaluateCustomer, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnCalibrate, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnOpenEvaluation, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnViewFeedback, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnViewFizzback, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnBusinessData, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.sttAnalyze, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnPreview, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnRequestPB, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnFindAudio, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnExtendRetention, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnViewRetentionRequests, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.btnCustomerData, 0);
            this.tableViewCommandPanel.Controls.SetChildIndex(this.styledSendManualAlert, 0);
            // 
            // graphViewPanel
            // 
            resources.ApplyResources(this.graphViewPanel, "graphViewPanel");
            // 
            // printTable
            // 
            resources.ApplyResources(this.printTable, "printTable");
            this.toolTip1.SetToolTip(this.printTable, resources.GetString("printTable.ToolTip"));
            // 
            // send
            // 
            resources.ApplyResources(this.send, "send");
            this.toolTip1.SetToolTip(this.send, resources.GetString("send.ToolTip"));
            this.send.Click += new System.EventHandler(this.send_Click);
            // 
            // save
            // 
            resources.ApplyResources(this.save, "save");
            this.toolTip1.SetToolTip(this.save, resources.GetString("save.ToolTip"));
            this.save.MouseMove += new System.Windows.Forms.MouseEventHandler(this.save_MouseMove);
            this.save.Click += new System.EventHandler(this.save_Click);
            // 
            // groupBy
            // 
            this.groupBy.DropDownWidth = 40;
            resources.ApplyResources(this.groupBy, "groupBy");
            // 
            // preferences
            // 
            resources.ApplyResources(this.preferences, "preferences");
            // 
            // tabsPanel
            // 
            resources.ApplyResources(this.tabsPanel, "tabsPanel");
            // 
            // blackLinePanel
            // 
            resources.ApplyResources(this.blackLinePanel, "blackLinePanel");
            // 
            // pnlChartSelection
            // 
            resources.ApplyResources(this.pnlChartSelection, "pnlChartSelection");
            // 
            // btnPrintGraph
            // 
            this.btnPrintGraph.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnPrintGraph, "btnPrintGraph");
            // 
            // lblQueryName
            // 
            resources.ApplyResources(this.lblQueryName, "lblQueryName");
            // 
            // btnGraphSettings
            // 
            this.btnGraphSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnGraphSettings, "btnGraphSettings");
            // 
            // btnInteractionScatterGraph
            // 
            this.btnInteractionScatterGraph.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnInteractionScatterGraph, "btnInteractionScatterGraph");
            this.btnInteractionScatterGraph.Click += new System.EventHandler(this.btnInteractionScatterGraph_Click);
            // 
            // btnTimeLineGraph
            // 
            this.btnTimeLineGraph.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnTimeLineGraph, "btnTimeLineGraph");
            this.btnTimeLineGraph.Click += new System.EventHandler(this.btnTimeLineGraph_Click);
            // 
            // btnDurationGraph
            // 
            this.btnDurationGraph.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnDurationGraph, "btnDurationGraph");
            this.btnDurationGraph.Click += new System.EventHandler(this.btnDurationGraph_Click);
            // 
            // btnInteractionGraph
            // 
            this.btnInteractionGraph.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.btnInteractionGraph, "btnInteractionGraph");
            this.btnInteractionGraph.Click += new System.EventHandler(this.btnInteractionGraph_Click);
            // 
            // pnlGraphCommand
            // 
            this.pnlGraphCommand.Controls.Add(this.btnPlayChart);
            this.pnlGraphCommand.Controls.Add(this.btnEvaluateAgentChart);
            this.pnlGraphCommand.Controls.Add(this.lblChartResults);
            resources.ApplyResources(this.pnlGraphCommand, "pnlGraphCommand");
            this.pnlGraphCommand.Controls.SetChildIndex(this.btnChartAbort, 0);
            this.pnlGraphCommand.Controls.SetChildIndex(this.btnChartSend, 0);
            this.pnlGraphCommand.Controls.SetChildIndex(this.btnChartSave, 0);
            this.pnlGraphCommand.Controls.SetChildIndex(this.lblChartResults, 0);
            this.pnlGraphCommand.Controls.SetChildIndex(this.btnEvaluateAgentChart, 0);
            this.pnlGraphCommand.Controls.SetChildIndex(this.btnPlayChart, 0);
            // 
            // btnChartSend
            // 
            resources.ApplyResources(this.btnChartSend, "btnChartSend");
            this.btnChartSend.Click += new System.EventHandler(this.btnChartSend_Click);
            // 
            // btnChartSave
            // 
            resources.ApplyResources(this.btnChartSave, "btnChartSave");
            this.toolTip1.SetToolTip(this.btnChartSave, resources.GetString("btnChartSave.ToolTip"));
            this.btnChartSave.Click += new System.EventHandler(this.btnChartSave_Click);
            // 
            // btnSaveAsTable
            // 
            resources.ApplyResources(this.btnSaveAsTable, "btnSaveAsTable");
            // 
            // abort
            // 
            resources.ApplyResources(this.abort, "abort");
            // 
            // movementBar
            // 
            resources.ApplyResources(this.movementBar, "movementBar");
            // 
            // stoptBar
            // 
            resources.ApplyResources(this.stoptBar, "stoptBar");
            // 
            // gridIcons
            // 
            this.gridIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("gridIcons.ImageStream")));
            this.gridIcons.Images.SetKeyName(0, "");
            this.gridIcons.Images.SetKeyName(1, "");
            this.gridIcons.Images.SetKeyName(2, "");
            this.gridIcons.Images.SetKeyName(3, "MessageIcon.bmp");
            this.gridIcons.Images.SetKeyName(4, "mail2.gif");
            this.gridIcons.Images.SetKeyName(5, "chat2.gif");
            this.gridIcons.Images.SetKeyName(6, "web2.gif");
            this.gridIcons.Images.SetKeyName(7, "video.gif");
            this.gridIcons.Images.SetKeyName(8, "Video_audio.gif");
            this.gridIcons.Images.SetKeyName(9, "Video_screen.gif");
            this.gridIcons.Images.SetKeyName(10, "Video_screen_audio.gif");
            this.gridIcons.Images.SetKeyName(11, "sms2.gif");
            // 
            // checkImage
            // 
            this.checkImage.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("checkImage.ImageStream")));
            this.checkImage.Images.SetKeyName(0, "");
            // 
            // results
            // 
            this.results.ContextMenu = this.operationsMenu;
            this.results.EmbeddedNavigator.Name = "";
            resources.ApplyResources(this.results, "results");
            this.results.Styles.AddReplace("NearStyle", new DevExpress.Utils.ViewStyle("NearStyle", "", new System.Drawing.Font("Microsoft Sans Serif", 8F), "", DevExpress.Utils.StyleOptions.UseHorzAlignment, true, false, false, DevExpress.Utils.HorzAlignment.Near, DevExpress.Utils.VertAlignment.Default, null, System.Drawing.SystemColors.Window, System.Drawing.SystemColors.WindowText));
            this.results.Styles.AddReplace("ColumnFilterButtonPressed", new DevExpress.Utils.ViewStyle("ColumnFilterButtonPressed", "GridView", new System.Drawing.Font("Microsoft Sans Serif", 8F), "", ((DevExpress.Utils.StyleOptions)((((((((((DevExpress.Utils.StyleOptions.StyleEnabled | DevExpress.Utils.StyleOptions.UseBackColor)
                                | DevExpress.Utils.StyleOptions.UseDrawEndEllipsis)
                                | DevExpress.Utils.StyleOptions.UseDrawFocusRect)
                                | DevExpress.Utils.StyleOptions.UseFont)
                                | DevExpress.Utils.StyleOptions.UseForeColor)
                                | DevExpress.Utils.StyleOptions.UseHorzAlignment)
                                | DevExpress.Utils.StyleOptions.UseImage)
                                | DevExpress.Utils.StyleOptions.UseWordWrap)
                                | DevExpress.Utils.StyleOptions.UseVertAlignment))), true, false, false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Utils.VertAlignment.Center, null, System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(207)))), ((int)(((byte)(206))))), System.Drawing.SystemColors.WindowText));
            this.results.Styles.AddReplace("PressedColumn", new DevExpress.Utils.ViewStyle("PressedColumn", "GridView", new System.Drawing.Font("Tahoma", 8.25F), "HeaderPanel", ((DevExpress.Utils.StyleOptions)(((DevExpress.Utils.StyleOptions.StyleEnabled | DevExpress.Utils.StyleOptions.UseBackColor)
                                | DevExpress.Utils.StyleOptions.UseForeColor))), true, false, false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Utils.VertAlignment.Center, null, System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(204)))), ((int)(((byte)(203))))), System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(94)))), ((int)(((byte)(104)))))));
            this.results.Styles.AddReplace("CenterStyle", new DevExpress.Utils.ViewStyle("CenterStyle", "", new System.Drawing.Font("Microsoft Sans Serif", 8F), "", DevExpress.Utils.StyleOptions.UseHorzAlignment, true, false, false, DevExpress.Utils.HorzAlignment.Center, DevExpress.Utils.VertAlignment.Default, null, System.Drawing.SystemColors.Window, System.Drawing.SystemColors.WindowText));
            this.results.Styles.AddReplace("FocusedGroup", new DevExpress.Utils.ViewStyle("FocusedGroup", "GridView", new System.Drawing.Font("Tahoma", 8.25F), "FocusedRow", ((DevExpress.Utils.StyleOptions)(((((DevExpress.Utils.StyleOptions.StyleEnabled | DevExpress.Utils.StyleOptions.UseBackColor)
                                | DevExpress.Utils.StyleOptions.UseDrawEndEllipsis)
                                | DevExpress.Utils.StyleOptions.UseDrawFocusRect)
                                | DevExpress.Utils.StyleOptions.UseForeColor))), false, false, false, DevExpress.Utils.HorzAlignment.Default, DevExpress.Utils.VertAlignment.Center, null, System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191))))), System.Drawing.Color.Black));
            // 
            // persistentRepository1
            // 
            this.persistentRepository1.Items.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit2,
            this.repositoryItemCheckEdit1});
            // 
            // imageRepository
            // 
            this.imageRepository.Images = this.gridIcons;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(222)))));
            this.gridView1.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(222)))));
            this.gridView1.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.ColumnFilterButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.gridView1.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            this.gridView1.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.gridView1.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.gridView1.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.Empty.BackColor = System.Drawing.Color.White;
            this.gridView1.Appearance.Empty.Options.UseBackColor = true;
            this.gridView1.Appearance.Empty.Options.UseTextOptions = true;
            this.gridView1.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(225)))));
            this.gridView1.Appearance.EvenRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.EvenRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView1.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridView1.Appearance.EvenRow.Options.UseFont = true;
            this.gridView1.Appearance.EvenRow.Options.UseForeColor = true;
            this.gridView1.Appearance.EvenRow.Options.UseTextOptions = true;
            this.gridView1.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView1.Appearance.FocusedCell.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.FocusedCell.Options.UseBackColor = true;
            this.gridView1.Appearance.FocusedCell.Options.UseFont = true;
            this.gridView1.Appearance.FocusedCell.Options.UseForeColor = true;
            this.gridView1.Appearance.FocusedCell.Options.UseTextOptions = true;
            this.gridView1.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.FocusedRow.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridView1.Appearance.FocusedRow.Options.UseTextOptions = true;
            this.gridView1.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(219)))), ((int)(((byte)(218)))));
            this.gridView1.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(219)))), ((int)(((byte)(218)))));
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(94)))), ((int)(((byte)(104)))));
            this.gridView1.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.gridView1.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gridView1.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridView1.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView1.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridView1.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridView1.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gridView1.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            this.gridView1.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView1.Appearance.HorzLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView1.Appearance.HorzLine.Options.UseBackColor = true;
            this.gridView1.Appearance.HorzLine.Options.UseForeColor = true;
            this.gridView1.Appearance.HorzLine.Options.UseTextOptions = true;
            this.gridView1.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(227)))));
            this.gridView1.Appearance.OddRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.OddRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView1.Appearance.OddRow.Options.UseBackColor = true;
            this.gridView1.Appearance.OddRow.Options.UseFont = true;
            this.gridView1.Appearance.OddRow.Options.UseForeColor = true;
            this.gridView1.Appearance.OddRow.Options.UseTextOptions = true;
            this.gridView1.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(186)))), ((int)(((byte)(189)))));
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.Row.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView1.Appearance.Row.Options.UseBackColor = true;
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.Row.Options.UseForeColor = true;
            this.gridView1.Appearance.Row.Options.UseTextOptions = true;
            this.gridView1.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView1.Appearance.SelectedRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView1.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
            this.gridView1.Appearance.SelectedRow.Options.UseBackColor = true;
            this.gridView1.Appearance.SelectedRow.Options.UseFont = true;
            this.gridView1.Appearance.SelectedRow.Options.UseForeColor = true;
            this.gridView1.Appearance.SelectedRow.Options.UseTextOptions = true;
            this.gridView1.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.TopNewRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(225)))));
            this.gridView1.Appearance.TopNewRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView1.Appearance.TopNewRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView1.Appearance.TopNewRow.Options.UseBackColor = true;
            this.gridView1.Appearance.TopNewRow.Options.UseFont = true;
            this.gridView1.Appearance.TopNewRow.Options.UseForeColor = true;
            this.gridView1.Appearance.TopNewRow.Options.UseTextOptions = true;
            this.gridView1.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView1.Appearance.VertLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView1.Appearance.VertLine.Options.UseBackColor = true;
            this.gridView1.Appearance.VertLine.Options.UseForeColor = true;
            this.gridView1.Appearance.VertLine.Options.UseTextOptions = true;
            this.gridView1.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.gridView1.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView1.OptionsBehavior.AutoSelectAllInEditor = false;
            this.gridView1.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsDetail.AllowZoomDetail = false;
            this.gridView1.OptionsMenu.EnableColumnMenu = false;
            this.gridView1.OptionsMenu.EnableFooterMenu = false;
            this.gridView1.OptionsMenu.EnableGroupPanelMenu = false;
            this.gridView1.OptionsNavigation.AutoMoveRowFocus = false;
            this.gridView1.OptionsNavigation.UseTabKey = false;
            this.gridView1.OptionsPrint.AutoWidth = false;
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.ColumnAutoWidth = false;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.EnableAppearanceOddRow = true;
            this.gridView1.OptionsView.ShowGroupPanel = false;
            this.gridView1.OptionsView.ShowIndicator = false;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            // 
            // btnEvaluateAgentChart
            // 
            this.btnEvaluateAgentChart.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnEvaluateAgentChart, "btnEvaluateAgentChart");
            this.btnEvaluateAgentChart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEvaluateAgentChart.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnEvaluateAgentChart.Name = "btnEvaluateAgentChart";
            this.toolTip1.SetToolTip(this.btnEvaluateAgentChart, resources.GetString("btnEvaluateAgentChart.ToolTip"));
            this.btnEvaluateAgentChart.Click += new System.EventHandler(this.btnEvaluateChart_Click);
            // 
            // btnPlayChart
            // 
            this.btnPlayChart.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnPlayChart, "btnPlayChart");
            this.btnPlayChart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlayChart.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnPlayChart.Name = "btnPlayChart";
            this.toolTip1.SetToolTip(this.btnPlayChart, resources.GetString("btnPlayChart.ToolTip"));
            this.btnPlayChart.MouseMove += new System.Windows.Forms.MouseEventHandler(this.btnPlayChart_MouseMove);
            this.btnPlayChart.Click += new System.EventHandler(this.btnPlayChart_Click);
            // 
            // play
            // 
            this.play.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.play, "play");
            this.play.Cursor = System.Windows.Forms.Cursors.Hand;
            this.play.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.play.Name = "play";
            this.toolTip1.SetToolTip(this.play, resources.GetString("play.ToolTip"));
            this.play.MouseMove += new System.Windows.Forms.MouseEventHandler(this.play_MouseMove);
            this.play.Click += new System.EventHandler(this.play_Click);
            // 
            // analyze
            // 
            this.analyze.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.analyze, "analyze");
            this.analyze.Cursor = System.Windows.Forms.Cursors.Hand;
            this.analyze.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.analyze.Name = "analyze";
            this.toolTip1.SetToolTip(this.analyze, resources.GetString("analyze.ToolTip"));
            this.analyze.Click += new System.EventHandler(this.analyze_Click);
            // 
            // btnEvaluateAgent
            // 
            this.btnEvaluateAgent.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnEvaluateAgent, "btnEvaluateAgent");
            this.btnEvaluateAgent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEvaluateAgent.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnEvaluateAgent.Name = "btnEvaluateAgent";
            this.toolTip1.SetToolTip(this.btnEvaluateAgent, resources.GetString("btnEvaluateAgent.ToolTip"));
            this.btnEvaluateAgent.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // lblChartResults
            // 
            resources.ApplyResources(this.lblChartResults, "lblChartResults");
            this.lblChartResults.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(93)))), ((int)(((byte)(107)))));
            this.lblChartResults.Name = "lblChartResults";
            // 
            // btnRetrieve
            // 
            this.btnRetrieve.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnRetrieve, "btnRetrieve");
            this.btnRetrieve.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRetrieve.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnRetrieve.Name = "btnRetrieve";
            this.toolTip1.SetToolTip(this.btnRetrieve, resources.GetString("btnRetrieve.ToolTip"));
            this.btnRetrieve.Click += new System.EventHandler(this.btnRetrieve_Click);
            // 
            // operationsMenu
            // 
            this.operationsMenu.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItemPlay,
            this.menuItemPlayVideoAsVoice,
            this.menuItemPreview,
            this.menuItemSeparator1,
            this.menuItemEvaluateAgent,
            this.menuItemEvaluateCustomer,
            this.menuItemCalibrate,
            this.menuItemOpenEvaluation,
            this.menuItemSeparator2,
            this.menuItemCreateCoaching,
            this.menuItemCreateCoachingWithEmptyEvaluation,
            this.menuItemCreateCoachingWithEmptyCalibration,
            this.menuItemSeparator7,
            this.menuItemCreateNPMCoaching,
            this.menuItemCreateClip,
            this.menuItemSeparator3,
            this.menuItemUserFlag,
            this.menuItemSetTaskFlag,
            this.menuItemBusinessData,
            this.menuItemCustomerData,
            this.menuItemAnalyze,
            this.menuItemSttAnalyze,
            this.menuItemSttTextViewer,
            this.menuItemDCATrain,
            this.menuItemPlayChain,
            this.menuItemShowRelatedCalls,
            this.menuItemCopyAppLauncherLink,
            this.menuItemSeparator4,
            this.menuItemViewFeedback,
            this.menuItemViewFizzback,
            this.menuItemMarkAsQm,
            this.menuItemSave,
            this.menuItemSaveAs,
            this.menuItemSendMail,
            this.menuItemRequestPB,
            this.menuItemRetrieve,
            this.menuItemSeparator5,
            this.menuItemDeleteSavedItems,
            this.menuItemExportInteractionId,
            this.menuItemSeperator6,
            this.menuItemExtendRetention,
            this.menuItemLitigationHold,
            this.menuItemSendManualAlert,
            this.menuItemSendInteractionsBackToEnrollment,
            this.menuItemConfirmInteractionsEnrollmentStatus});
            this.operationsMenu.Popup += new System.EventHandler(this.operationsMenu_Popup);
            // 
            // menuItemPlay
            // 
            this.menuItemPlay.Index = 0;
            resources.ApplyResources(this.menuItemPlay, "menuItemPlay");
            this.menuItemPlay.Click += new System.EventHandler(this.play_Click);
            // 
            // menuItemPlayVideoAsVoice
            // 
            this.menuItemPlayVideoAsVoice.Index = 1;
            resources.ApplyResources(this.menuItemPlayVideoAsVoice, "menuItemPlayVideoAsVoice");
            this.menuItemPlayVideoAsVoice.Click += new System.EventHandler(this.playVoiceOnly_click);
            // 
            // menuItemPreview
            // 
            this.menuItemPreview.Index = 2;
            resources.ApplyResources(this.menuItemPreview, "menuItemPreview");
            this.menuItemPreview.Click += new System.EventHandler(this.menuItemPreview_Click);
            // 
            // menuItemSeparator1
            // 
            this.menuItemSeparator1.Index = 3;
            resources.ApplyResources(this.menuItemSeparator1, "menuItemSeparator1");
            // 
            // menuItemEvaluateAgent
            // 
            this.menuItemEvaluateAgent.Index = 4;
            resources.ApplyResources(this.menuItemEvaluateAgent, "menuItemEvaluateAgent");
            this.menuItemEvaluateAgent.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // menuItemEvaluateCustomer
            // 
            this.menuItemEvaluateCustomer.Index = 5;
            resources.ApplyResources(this.menuItemEvaluateCustomer, "menuItemEvaluateCustomer");
            this.menuItemEvaluateCustomer.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // menuItemCalibrate
            // 
            this.menuItemCalibrate.Index = 6;
            resources.ApplyResources(this.menuItemCalibrate, "menuItemCalibrate");
            this.menuItemCalibrate.Click += new System.EventHandler(this.btnCalibrate_Click);
            // 
            // menuItemOpenEvaluation
            // 
            this.menuItemOpenEvaluation.Index = 7;
            resources.ApplyResources(this.menuItemOpenEvaluation, "menuItemOpenEvaluation");
            this.menuItemOpenEvaluation.Click += new System.EventHandler(this.btnOpenEvaluation_Click);
            // 
            // menuItemSeparator2
            // 
            this.menuItemSeparator2.Index = 8;
            resources.ApplyResources(this.menuItemSeparator2, "menuItemSeparator2");
            // 
            // menuItemCreateCoaching
            // 
            this.menuItemCreateCoaching.Index = 9;
            resources.ApplyResources(this.menuItemCreateCoaching, "menuItemCreateCoaching");
            this.menuItemCreateCoaching.Click += new System.EventHandler(this.btncreatePackage_Click);
            // 
            // menuItemCreateCoachingWithEmptyEvaluation
            // 
            this.menuItemCreateCoachingWithEmptyEvaluation.Index = 10;
            resources.ApplyResources(this.menuItemCreateCoachingWithEmptyEvaluation, "menuItemCreateCoachingWithEmptyEvaluation");
            this.menuItemCreateCoachingWithEmptyEvaluation.Click += new System.EventHandler(this.menuItemCreateCoachingPackageWithEmptyEvaluation_Click);
            // 
            // menuItemCreateCoachingWithEmptyCalibration
            // 
            this.menuItemCreateCoachingWithEmptyCalibration.Index = 11;
            resources.ApplyResources(this.menuItemCreateCoachingWithEmptyCalibration, "menuItemCreateCoachingWithEmptyCalibration");
            this.menuItemCreateCoachingWithEmptyCalibration.Click += new System.EventHandler(this.menuItemCreateCoachingPackageWithEmptyCalibration_Click);
            // 
            // menuItemCreateClip
            // 
            this.menuItemCreateClip.Index = 12;
            resources.ApplyResources(this.menuItemCreateClip, "menuItemCreateClip");
            this.menuItemCreateClip.Click += new System.EventHandler(this.btnCreateClip_Click);
            // 
            // menuItemSeparator3
            // 
            this.menuItemSeparator3.Index = 13;
            resources.ApplyResources(this.menuItemSeparator3, "menuItemSeparator3");
            // 
            // menuItemCreateNPMCoaching
            // 
            this.menuItemCreateNPMCoaching.Index = 14;
            resources.ApplyResources(this.menuItemCreateNPMCoaching, "menuItemCreateNPMCoaching");
            this.menuItemCreateNPMCoaching.Click += new System.EventHandler(this.btnCreateNPMPackage_Click);
            // 
            // menuItemSeparator7
            // 
            this.menuItemSeparator7.Index = 15;
            resources.ApplyResources(this.menuItemSeparator7, "menuItemSeparator3");
            // 
            // menuItemUserFlag
            // 
            this.menuItemUserFlag.Index = 16;
            this.menuItemUserFlag.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItemRemoveUserFlag,
            this.menuItemUserRedFlag,
            this.menuItemUserBlueFlag,
            this.menuItemUserYellowFlag,
            this.menuItemUserGreenFlag,
            this.menuItemUserOrangeFlag,
            this.menuItemUserPurpleFlag});
            resources.ApplyResources(this.menuItemUserFlag, "menuItemUserFlag");
            // 
            // menuItemRemoveUserFlag
            // 
            this.menuItemRemoveUserFlag.Index = 0;
            resources.ApplyResources(this.menuItemRemoveUserFlag, "menuItemRemoveUserFlag");
            this.menuItemRemoveUserFlag.Click += new System.EventHandler(this.menuItemRemoveUserFlag_Click);
            // 
            // menuItemUserRedFlag
            // 
            this.menuItemUserRedFlag.Index = 1;
            resources.ApplyResources(this.menuItemUserRedFlag, "menuItemUserRedFlag");
            this.menuItemUserRedFlag.Click += new System.EventHandler(this.menuItemUserRedFlag_Click);
            // 
            // menuItemUserBlueFlag
            // 
            this.menuItemUserBlueFlag.Index = 2;
            resources.ApplyResources(this.menuItemUserBlueFlag, "menuItemUserBlueFlag");
            this.menuItemUserBlueFlag.Click += new System.EventHandler(this.menuItemUserBlueFlag_Click);
            // 
            // menuItemUserYellowFlag
            // 
            this.menuItemUserYellowFlag.Index = 3;
            resources.ApplyResources(this.menuItemUserYellowFlag, "menuItemUserYellowFlag");
            this.menuItemUserYellowFlag.Click += new System.EventHandler(this.menuItemUserYellowFlag_Click);
            // 
            // menuItemUserGreenFlag
            // 
            this.menuItemUserGreenFlag.Index = 4;
            resources.ApplyResources(this.menuItemUserGreenFlag, "menuItemUserGreenFlag");
            this.menuItemUserGreenFlag.Click += new System.EventHandler(this.menuItemUserGreenFlag_Click);
            // 
            // menuItemUserOrangeFlag
            // 
            this.menuItemUserOrangeFlag.Index = 5;
            resources.ApplyResources(this.menuItemUserOrangeFlag, "menuItemUserOrangeFlag");
            this.menuItemUserOrangeFlag.Click += new System.EventHandler(this.menuItemUserOrangeFlag_Click);
            // 
            // menuItemUserPurpleFlag
            // 
            this.menuItemUserPurpleFlag.Index = 6;
            resources.ApplyResources(this.menuItemUserPurpleFlag, "menuItemUserPurpleFlag");
            this.menuItemUserPurpleFlag.Click += new System.EventHandler(this.menuItemUserPurpleFlag_Click);
            // 
            // menuItemSetTaskFlag
            // 
            this.menuItemSetTaskFlag.Index = 17;
            this.menuItemSetTaskFlag.MenuItems.AddRange(new System.Windows.Forms.MenuItem[] {
            this.menuItemNotReviewed,
            this.menuItemReviewed,
            this.menuItemApproveForCategory,
            this.menuItemFollowUp,
            this.menuItemRemoveFromCategory});
            resources.ApplyResources(this.menuItemSetTaskFlag, "menuItemSetTaskFlag");
            // 
            // menuItemNotReviewed
            // 
            this.menuItemNotReviewed.Index = 0;
            resources.ApplyResources(this.menuItemNotReviewed, "menuItemNotReviewed");
            this.menuItemNotReviewed.Click += new System.EventHandler(this.menuItemNotReviewed_Click);
            // 
            // menuItemReviewed
            // 
            this.menuItemReviewed.Index = 1;
            resources.ApplyResources(this.menuItemReviewed, "menuItemReviewed");
            this.menuItemReviewed.Click += new System.EventHandler(this.menuItemReviewed_Click);
            // 
            // menuItemApproveForCategory
            // 
            this.menuItemApproveForCategory.Index = 2;
            resources.ApplyResources(this.menuItemApproveForCategory, "menuItemApproveForCategory");
            this.menuItemApproveForCategory.Click += new System.EventHandler(this.menuItemApproveForCategory_Click);
            // 
            // menuItemFollowUp
            // 
            this.menuItemFollowUp.Index = 3;
            resources.ApplyResources(this.menuItemFollowUp, "menuItemFollowUp");
            this.menuItemFollowUp.Click += new System.EventHandler(this.menuItemFollowUp_Click);
            // 
            // menuItemRemoveFromCategory
            // 
            this.menuItemRemoveFromCategory.Index = 4;
            resources.ApplyResources(this.menuItemRemoveFromCategory, "menuItemRemoveFromCategory");
            this.menuItemRemoveFromCategory.Click += new System.EventHandler(this.menuItemRemoveFromCategory_Click);
            // 
            // menuItemBusinessData
            // 
            this.menuItemBusinessData.Index = 18;
            resources.ApplyResources(this.menuItemBusinessData, "menuItemBusinessData");
            this.menuItemBusinessData.Click += new System.EventHandler(this.btnBusinessData_Click);
            // 
            // menuItemCustomerData
            // 
            this.menuItemCustomerData.Index = 19;
            resources.ApplyResources(this.menuItemCustomerData, "menuItemCustomerData");
            this.menuItemCustomerData.Click += new System.EventHandler(this.customerData_Click);
            // 
            // menuItemAnalyze
            // 
            this.menuItemAnalyze.Index = 20;
            resources.ApplyResources(this.menuItemAnalyze, "menuItemAnalyze");
            this.menuItemAnalyze.Click += new System.EventHandler(this.analyze_Click);
            // 
            // menuItemSttAnalyze
            // 
            this.menuItemSttAnalyze.Index = 21;
            resources.ApplyResources(this.menuItemSttAnalyze, "menuItemSttAnalyze");
            this.menuItemSttAnalyze.Click += new System.EventHandler(this.sttAnalyze_Click);
            // 
            // menuItemSttTextViewer
            // 
            this.menuItemSttTextViewer.Index = 22;
            resources.ApplyResources(this.menuItemSttTextViewer, "menuItemSttTextViewer");
            this.menuItemSttTextViewer.Click += new System.EventHandler(this.sttOpenTextViewer_Click);
            // 
            // menuItemDCATrain
            // 
            this.menuItemDCATrain.Index = 23;
            resources.ApplyResources(this.menuItemDCATrain, "menuItemDCATrain");
            this.menuItemDCATrain.Click += new System.EventHandler(this.DCATrain_Click);
            // 
            // menuItemPlayChain
            // 
            this.menuItemPlayChain.Index = 24;
            resources.ApplyResources(this.menuItemPlayChain, "menuItemPlayChain");
            this.menuItemPlayChain.Click += new System.EventHandler(this.menuItemPlayChain_Click);
            // 
            // menuItemShowRelatedCalls
            // 
            this.menuItemShowRelatedCalls.Index = 25;
            resources.ApplyResources(this.menuItemShowRelatedCalls, "menuItemShowRelatedCalls");
            this.menuItemShowRelatedCalls.Click += new System.EventHandler(this.menuItemShowRelatedCalls_Click);

            // 
            // menuItemSendManualAlert
            // 
            this.menuItemSendManualAlert.Index = 26;
            resources.ApplyResources(this.menuItemSendManualAlert, "menuItemSendManualAlert");
            this.menuItemSendManualAlert.Click += new System.EventHandler(this.menuItemSendManualAlert_Click);
            // 
            // menuItemSendInteractionsBackToEnrollment Ziv
            // 
            this.menuItemSendInteractionsBackToEnrollment.Index = 39;
            resources.ApplyResources(this.menuItemSendInteractionsBackToEnrollment, "menuItemSendInteractionsBackToEnrollment");
            this.menuItemSendInteractionsBackToEnrollment.Click += new System.EventHandler(this.menuItemSendInteractionsBackToEnrollment_Click);
            // 
            // menuItemSendInteractionsBackToEnrollment Ziv
            // 
            this.menuItemConfirmInteractionsEnrollmentStatus.Index = 40;
            resources.ApplyResources(this.menuItemConfirmInteractionsEnrollmentStatus, "menuItemConfirmInteractionsEnrollmentStatus");
            this.menuItemConfirmInteractionsEnrollmentStatus.Click += new System.EventHandler(this.menuItemConfirmInteractionsEnrollmentStatus_Click);
            // 
            // menuItemSeparator4
            // 
            this.menuItemSeparator4.Index = 26;
            resources.ApplyResources(this.menuItemSeparator4, "menuItemSeparator4");
            // 
            // menuItemViewFeedback
            // 
            this.menuItemViewFeedback.Index = 27;
            resources.ApplyResources(this.menuItemViewFeedback, "menuItemViewFeedback");
            this.menuItemViewFeedback.Click += new System.EventHandler(this.btnViewFeedback_Click);
            // 
            // menuItemViewFizzback
            // 
            this.menuItemViewFizzback.Index = 28;
            resources.ApplyResources(this.menuItemViewFizzback, "menuItemViewFizzback");
            this.menuItemViewFizzback.Click += new System.EventHandler(this.btnViewFizzback_Click);
            // 
            // menuItemMarkAsQm
            // 
            this.menuItemMarkAsQm.Index = 29;
            resources.ApplyResources(this.menuItemMarkAsQm, "menuItemMarkAsQm");
            this.menuItemMarkAsQm.Click += new System.EventHandler(this.btnMarkAsQM_Click);
            // 
            // menuItemSave
            // 
            this.menuItemSave.Index = 30;
            resources.ApplyResources(this.menuItemSave, "menuItemSave");
            this.menuItemSave.Click += new System.EventHandler(this.save_Click);
            // 
            // menuItemSaveAs
            // 
            this.menuItemSaveAs.Index = 31;
            resources.ApplyResources(this.menuItemSaveAs, "menuItemSaveAs");
            this.menuItemSaveAs.Click += new System.EventHandler(this.SaveVideo_Click);
            // 
            // menuItemSendMail
            // 
            this.menuItemSendMail.Index = 32;
            resources.ApplyResources(this.menuItemSendMail, "menuItemSendMail");
            this.menuItemSendMail.Click += new System.EventHandler(this.send_Click);

            // 
            // menuItemCopyAppLauncherLink
            // 
            this.menuItemCopyAppLauncherLink.Index = 33;
            resources.ApplyResources(this.menuItemCopyAppLauncherLink, "menuItemCopyAppLauncherLink");
            this.menuItemCopyAppLauncherLink.Click += new System.EventHandler(this.menuItemCopyAppLauncherLink_Click);

            // 
            // menuItemRequestPB
            // 
            this.menuItemRequestPB.Index = 34;
            resources.ApplyResources(this.menuItemRequestPB, "menuItemRequestPB");
            this.menuItemRequestPB.Click += new System.EventHandler(this.menuItemRequestPB_Click);
            // 
            // menuItemRetrieve
            // 
            this.menuItemRetrieve.Index = 35;
            resources.ApplyResources(this.menuItemRetrieve, "menuItemRetrieve");
            this.menuItemRetrieve.Click += new System.EventHandler(this.btnRetrieve_Click);
            // 
            // menuItemSeparator5
            // 
            this.menuItemSeparator5.Index = 36;
            resources.ApplyResources(this.menuItemSeparator5, "menuItemSeparator5");
            // 
            // menuItemDeleteSavedItems
            // 
            this.menuItemDeleteSavedItems.Index = 37;
            resources.ApplyResources(this.menuItemDeleteSavedItems, "menuItemDeleteSavedItems");
            this.menuItemDeleteSavedItems.Click += new System.EventHandler(this.menuItemDeleteSavedItems_Click);
            // 
            // menuItemExportInteractionId
            // 
            this.menuItemExportInteractionId.Index = 38;
            resources.ApplyResources(this.menuItemExportInteractionId, "menuItemExportInteractionId");
            this.menuItemExportInteractionId.Click += new System.EventHandler(this.menuItemExportInteractionId_Click);
            // 
            // menuItemSeperator6
            // 
            this.menuItemSeperator6.Index = 39;
            resources.ApplyResources(this.menuItemSeperator6, "menuItemSeperator6");
            // 
            // menuItemExtendRetention
            // 
            this.menuItemExtendRetention.Index = 40;
            resources.ApplyResources(this.menuItemExtendRetention, "menuItemExtendRetention");
            this.menuItemExtendRetention.Click += new System.EventHandler(this.menuItemExtendRetention_Click);
            // 
            // callInformation
            // 
            this.callInformation.Culture = null;
            resources.ApplyResources(this.callInformation, "callInformation");
            this.callInformation.Name = "callInformation";
            // 
            // menuItemLitigationHold
            // 
            this.menuItemLitigationHold.Index = 41;
            resources.ApplyResources(this.menuItemLitigationHold, "menuItemLitigationHold");
            this.menuItemLitigationHold.Click += new System.EventHandler(this.menuItemLitigationHold_Click);
            // 
            // btncreatePackage
            // 
            this.btncreatePackage.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btncreatePackage, "btncreatePackage");
            this.btncreatePackage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btncreatePackage.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btncreatePackage.Name = "btncreatePackage";
            this.toolTip1.SetToolTip(this.btncreatePackage, resources.GetString("btncreatePackage.ToolTip"));
            this.btncreatePackage.Click += new System.EventHandler(this.btncreatePackage_Click);
            // 
            // btnCreateNPMPackage
            // 
            this.btnCreateNPMPackage.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            resources.ApplyResources(this.btnCreateNPMPackage, "btnCreateNPMPackage");
            this.btnCreateNPMPackage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateNPMPackage.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnCreateNPMPackage.Name = "btnCreateNPMPackage";
            this.toolTip1.SetToolTip(this.btnCreateNPMPackage, resources.GetString("btnCreateNPMPackage.ToolTip"));
            this.btnCreateNPMPackage.Click += new System.EventHandler(this.btnCreateNPMPackage_Click);
            // 
            // btnCreateClip
            // 
            this.btnCreateClip.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnCreateClip, "btnCreateClip");
            this.btnCreateClip.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateClip.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnCreateClip.Name = "btnCreateClip";
            this.toolTip1.SetToolTip(this.btnCreateClip, resources.GetString("btnCreateClip.ToolTip"));
            this.btnCreateClip.Click += new System.EventHandler(this.btnCreateClip_Click);
            // 
            // btnMarkAsQM
            // 
            this.btnMarkAsQM.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnMarkAsQM, "btnMarkAsQM");
            this.btnMarkAsQM.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkAsQM.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnMarkAsQM.Name = "btnMarkAsQM";
            this.toolTip1.SetToolTip(this.btnMarkAsQM, resources.GetString("btnMarkAsQM.ToolTip"));
            this.btnMarkAsQM.Click += new System.EventHandler(this.btnMarkAsQM_Click);
            // 
            // gridView2
            // 
            this.gridView2.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(219)))), ((int)(((byte)(222)))));
            this.gridView2.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.ColumnFilterButton.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.gridView2.Appearance.ColumnFilterButton.Options.UseTextOptions = true;
            this.gridView2.Appearance.ColumnFilterButton.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(207)))), ((int)(((byte)(206)))));
            this.gridView2.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.gridView2.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.gridView2.Appearance.ColumnFilterButtonActive.Options.UseTextOptions = true;
            this.gridView2.Appearance.ColumnFilterButtonActive.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.Empty.BackColor = System.Drawing.Color.White;
            this.gridView2.Appearance.Empty.Options.UseBackColor = true;
            this.gridView2.Appearance.Empty.Options.UseTextOptions = true;
            this.gridView2.Appearance.Empty.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(225)))));
            this.gridView2.Appearance.EvenRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.EvenRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.EvenRow.Options.UseBackColor = true;
            this.gridView2.Appearance.EvenRow.Options.UseFont = true;
            this.gridView2.Appearance.EvenRow.Options.UseForeColor = true;
            this.gridView2.Appearance.EvenRow.Options.UseTextOptions = true;
            this.gridView2.Appearance.EvenRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.FocusedCell.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView2.Appearance.FocusedCell.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.FocusedCell.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.FocusedCell.Options.UseBackColor = true;
            this.gridView2.Appearance.FocusedCell.Options.UseFont = true;
            this.gridView2.Appearance.FocusedCell.Options.UseForeColor = true;
            this.gridView2.Appearance.FocusedCell.Options.UseTextOptions = true;
            this.gridView2.Appearance.FocusedCell.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView2.Appearance.FocusedRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.FocusedRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.FocusedRow.Options.UseBackColor = true;
            this.gridView2.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView2.Appearance.FocusedRow.Options.UseForeColor = true;
            this.gridView2.Appearance.FocusedRow.Options.UseTextOptions = true;
            this.gridView2.Appearance.FocusedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(219)))), ((int)(((byte)(218)))));
            this.gridView2.Appearance.HeaderPanel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(94)))), ((int)(((byte)(104)))));
            this.gridView2.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.gridView2.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView2.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.gridView2.Appearance.HeaderPanel.Options.UseTextOptions = true;
            this.gridView2.Appearance.HeaderPanel.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridView2.Appearance.HeaderPanel.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView2.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.HideSelectionRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.gridView2.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridView2.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.gridView2.Appearance.HideSelectionRow.Options.UseTextOptions = true;
            this.gridView2.Appearance.HideSelectionRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView2.Appearance.HorzLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView2.Appearance.HorzLine.Options.UseBackColor = true;
            this.gridView2.Appearance.HorzLine.Options.UseForeColor = true;
            this.gridView2.Appearance.HorzLine.Options.UseTextOptions = true;
            this.gridView2.Appearance.HorzLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(227)))));
            this.gridView2.Appearance.OddRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.OddRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.OddRow.Options.UseBackColor = true;
            this.gridView2.Appearance.OddRow.Options.UseFont = true;
            this.gridView2.Appearance.OddRow.Options.UseForeColor = true;
            this.gridView2.Appearance.OddRow.Options.UseTextOptions = true;
            this.gridView2.Appearance.OddRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(186)))), ((int)(((byte)(189)))));
            this.gridView2.Appearance.Row.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.Row.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.Row.Options.UseBackColor = true;
            this.gridView2.Appearance.Row.Options.UseFont = true;
            this.gridView2.Appearance.Row.Options.UseForeColor = true;
            this.gridView2.Appearance.Row.Options.UseTextOptions = true;
            this.gridView2.Appearance.Row.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(187)))), ((int)(((byte)(191)))));
            this.gridView2.Appearance.SelectedRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.SelectedRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.SelectedRow.Options.UseBackColor = true;
            this.gridView2.Appearance.SelectedRow.Options.UseFont = true;
            this.gridView2.Appearance.SelectedRow.Options.UseForeColor = true;
            this.gridView2.Appearance.SelectedRow.Options.UseTextOptions = true;
            this.gridView2.Appearance.SelectedRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.TopNewRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(225)))));
            this.gridView2.Appearance.TopNewRow.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gridView2.Appearance.TopNewRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.Appearance.TopNewRow.Options.UseBackColor = true;
            this.gridView2.Appearance.TopNewRow.Options.UseFont = true;
            this.gridView2.Appearance.TopNewRow.Options.UseForeColor = true;
            this.gridView2.Appearance.TopNewRow.Options.UseTextOptions = true;
            this.gridView2.Appearance.TopNewRow.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView2.Appearance.VertLine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView2.Appearance.VertLine.Options.UseBackColor = true;
            this.gridView2.Appearance.VertLine.Options.UseForeColor = true;
            this.gridView2.Appearance.VertLine.Options.UseTextOptions = true;
            this.gridView2.Appearance.VertLine.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.gridView2.Appearance.VertLine.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.gridView2.AppearancePrint.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(225)))));
            this.gridView2.AppearancePrint.EvenRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView2.AppearancePrint.EvenRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.AppearancePrint.EvenRow.Options.UseBackColor = true;
            this.gridView2.AppearancePrint.EvenRow.Options.UseFont = true;
            this.gridView2.AppearancePrint.EvenRow.Options.UseForeColor = true;
            this.gridView2.AppearancePrint.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(219)))), ((int)(((byte)(218)))));
            this.gridView2.AppearancePrint.HeaderPanel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Bold);
            this.gridView2.AppearancePrint.HeaderPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.gridView2.AppearancePrint.HeaderPanel.Options.UseBackColor = true;
            this.gridView2.AppearancePrint.HeaderPanel.Options.UseFont = true;
            this.gridView2.AppearancePrint.HeaderPanel.Options.UseForeColor = true;
            this.gridView2.AppearancePrint.Lines.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView2.AppearancePrint.Lines.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(152)))), ((int)(((byte)(175)))));
            this.gridView2.AppearancePrint.Lines.Options.UseBackColor = true;
            this.gridView2.AppearancePrint.Lines.Options.UseForeColor = true;
            this.gridView2.AppearancePrint.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(225)))), ((int)(((byte)(227)))));
            this.gridView2.AppearancePrint.OddRow.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView2.AppearancePrint.OddRow.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.AppearancePrint.OddRow.Options.UseBackColor = true;
            this.gridView2.AppearancePrint.OddRow.Options.UseFont = true;
            this.gridView2.AppearancePrint.OddRow.Options.UseForeColor = true;
            this.gridView2.AppearancePrint.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(173)))), ((int)(((byte)(186)))), ((int)(((byte)(189)))));
            this.gridView2.AppearancePrint.Row.Font = new System.Drawing.Font("Verdana", 8.25F);
            this.gridView2.AppearancePrint.Row.ForeColor = System.Drawing.SystemColors.WindowText;
            this.gridView2.AppearancePrint.Row.Options.UseBackColor = true;
            this.gridView2.AppearancePrint.Row.Options.UseFont = true;
            this.gridView2.AppearancePrint.Row.Options.UseForeColor = true;
            this.gridView2.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView2.GridControl = this.segResults;
            this.gridView2.Name = "gridView2";
            this.gridView2.OptionsBehavior.AutoSelectAllInEditor = false;
            this.gridView2.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.gridView2.OptionsBehavior.Editable = false;
            this.gridView2.OptionsDetail.AllowZoomDetail = false;
            this.gridView2.OptionsMenu.EnableColumnMenu = false;
            this.gridView2.OptionsMenu.EnableFooterMenu = false;
            this.gridView2.OptionsMenu.EnableGroupPanelMenu = false;
            this.gridView2.OptionsNavigation.AutoMoveRowFocus = false;
            this.gridView2.OptionsNavigation.UseTabKey = false;
            this.gridView2.OptionsPrint.AutoWidth = false;
            this.gridView2.OptionsPrint.EnableAppearanceEvenRow = true;
            this.gridView2.OptionsPrint.EnableAppearanceOddRow = true;
            this.gridView2.OptionsPrint.UsePrintStyles = true;
            this.gridView2.OptionsSelection.MultiSelect = true;
            this.gridView2.OptionsView.ColumnAutoWidth = false;
            this.gridView2.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView2.OptionsView.EnableAppearanceOddRow = true;
            this.gridView2.OptionsView.ShowGroupPanel = false;
            this.gridView2.OptionsView.ShowIndicator = false;
            this.gridView2.PaintStyleName = "Flat";
            this.gridView2.ResizeDetailRow = true;
            this.gridView2.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowForFocusedRow;
            this.gridView2.EndSorting += new System.EventHandler(this.gridView2_EndSorting);
            this.gridView2.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView2_FocusedRowChanged);
            this.gridView2.FocusedColumnChanged += new DevExpress.XtraGrid.Views.Base.FocusedColumnChangedEventHandler(this.gridView2_FocusedColumnChanged);
            this.gridView2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gridView2_KeyDown);
            this.gridView2.RowCellDefaultAlignment += new DevExpress.XtraGrid.Views.Base.RowCellAlignmentEventHandler(this.gridView2_RowCellDefaultAlignment);
            this.gridView2.ColumnFilterChanged += new System.EventHandler(this.gridView_ColumnFilterChanged);
            this.gridView2.CustomFilterDialog += new DevExpress.XtraGrid.Views.Grid.CustomFilterDialogEventHandler(this.gridView_ShowCustomFilterDialog);
            // 
            // segResults
            // 
            this.segResults.ContextMenu = this.operationsMenu;
            resources.ApplyResources(this.segResults, "segResults");
            this.segResults.EmbeddedNavigator.Name = global::NiceApplications.NBAClient.InteractionQuery.InteractionResources.INI_TYPE_NOVALUE;
            this.segResults.ExternalRepository = this.persistentRepository1;
            this.segResults.MainView = this.gridView2;
            this.segResults.Name = "segResults";
            this.segResults.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView2});
            this.segResults.QueryContinueDrag += new System.Windows.Forms.QueryContinueDragEventHandler(this.segResults_QueryContinueDrag);
            this.segResults.DoubleClick += new System.EventHandler(this.segResults_DoubleClick);
            this.segResults.MouseUp += new System.Windows.Forms.MouseEventHandler(this.results_MouseUp);
            this.segResults.MouseMove += new System.Windows.Forms.MouseEventHandler(this.results_MouseMove);
            this.segResults.MouseDown += new System.Windows.Forms.MouseEventHandler(this.segResults_MouseDown);
            this.segResults.KeyUp += new System.Windows.Forms.KeyEventHandler(this.segResults_KeyUp);
            // 
            // btnEvaluateCustomer
            // 
            this.btnEvaluateCustomer.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnEvaluateCustomer, "btnEvaluateCustomer");
            this.btnEvaluateCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEvaluateCustomer.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnEvaluateCustomer.Name = "btnEvaluateCustomer";
            this.toolTip1.SetToolTip(this.btnEvaluateCustomer, resources.GetString("btnEvaluateCustomer.ToolTip"));
            this.btnEvaluateCustomer.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnCalibrate
            // 
            this.btnCalibrate.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnCalibrate, "btnCalibrate");
            this.btnCalibrate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalibrate.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnCalibrate.Name = "btnCalibrate";
            this.toolTip1.SetToolTip(this.btnCalibrate, resources.GetString("btnCalibrate.ToolTip"));
            this.btnCalibrate.Click += new System.EventHandler(this.btnCalibrate_Click);
            // 
            // btnOpenEvaluation
            // 
            this.btnOpenEvaluation.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnOpenEvaluation, "btnOpenEvaluation");
            this.btnOpenEvaluation.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenEvaluation.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnOpenEvaluation.Name = "btnOpenEvaluation";
            this.toolTip1.SetToolTip(this.btnOpenEvaluation, resources.GetString("btnOpenEvaluation.ToolTip"));
            this.btnOpenEvaluation.Click += new System.EventHandler(this.btnOpenEvaluation_Click);
            // 
            // btnViewFeedback
            // 
            this.btnViewFeedback.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnViewFeedback, "btnViewFeedback");
            this.btnViewFeedback.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewFeedback.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnViewFeedback.Name = "btnViewFeedback";
            this.toolTip1.SetToolTip(this.btnViewFeedback, resources.GetString("btnViewFeedback.ToolTip"));
            this.btnViewFeedback.Click += new System.EventHandler(this.btnViewFeedback_Click);
            // 
            // btnViewFizzback
            // 
            this.btnViewFizzback.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnViewFizzback, "btnViewFeedback");
            this.btnViewFizzback.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewFizzback.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnViewFizzback.Name = "btnViewFizzback";
            this.toolTip1.SetToolTip(this.btnViewFizzback, resources.GetString("btnViewFeedback.ToolTip"));
            this.btnViewFizzback.Click += new System.EventHandler(this.btnViewFizzback_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Lime;
            this.imageList1.Images.SetKeyName(0, "");
            this.imageList1.Images.SetKeyName(1, "");
            this.imageList1.Images.SetKeyName(2, "");
            this.imageList1.Images.SetKeyName(3, "");
            this.imageList1.Images.SetKeyName(4, "");
            this.imageList1.Images.SetKeyName(5, "");
            this.imageList1.Images.SetKeyName(6, "");
            this.imageList1.Images.SetKeyName(7, "");
            this.imageList1.Images.SetKeyName(8, "");
            this.imageList1.Images.SetKeyName(9, "");
            this.imageList1.Images.SetKeyName(10, "");
            this.imageList1.Images.SetKeyName(11, "");
            this.imageList1.Images.SetKeyName(12, "");
            this.imageList1.Images.SetKeyName(13, "");
            this.imageList1.Images.SetKeyName(14, "");
            this.imageList1.Images.SetKeyName(15, "");
            this.imageList1.Images.SetKeyName(16, "");
            this.imageList1.Images.SetKeyName(17, "");
            this.imageList1.Images.SetKeyName(18, "");
            this.imageList1.Images.SetKeyName(19, "");
            this.imageList1.Images.SetKeyName(20, "");
            this.imageList1.Images.SetKeyName(21, "");
            this.imageList1.Images.SetKeyName(22, "");
            this.imageList1.Images.SetKeyName(23, "");
            this.imageList1.Images.SetKeyName(24, "");
            this.imageList1.Images.SetKeyName(25, "");
            this.imageList1.Images.SetKeyName(26, "");
            this.imageList1.Images.SetKeyName(27, "");
            this.imageList1.Images.SetKeyName(28, "");
            this.imageList1.Images.SetKeyName(29, "");
            this.imageList1.Images.SetKeyName(30, "");
            this.imageList1.Images.SetKeyName(31, "");
            this.imageList1.Images.SetKeyName(32, "");
            this.imageList1.Images.SetKeyName(33, "");
            this.imageList1.Images.SetKeyName(34, "");
            this.imageList1.Images.SetKeyName(35, "");
            this.imageList1.Images.SetKeyName(36, "");
            this.imageList1.Images.SetKeyName(37, "");
            this.imageList1.Images.SetKeyName(38, "square_but.gif");
            this.imageList1.Images.SetKeyName(39, "View_Extend_Retention_Requests.gif");
            this.imageList1.Images.SetKeyName(40, "ICON_segmentation_analysis.gif");
            this.imageList1.Images.SetKeyName(41, "ICONopen_chain_by_customer.bmp");
            this.imageList1.Images.SetKeyName(42, "square_but_safe.gif");
            this.imageList1.Images.SetKeyName(43, "Fraud_contextmenu.gif");
            this.imageList1.Images.SetKeyName(44, "icon_16-16.gif");
            this.imageList1.Images.SetKeyName(45, "Show_Related.png");
            this.imageList1.Images.SetKeyName(46, "export_icon_white_edges.png");
            this.imageList1.Images.SetKeyName(47, "");
            this.imageList1.Images.SetKeyName(48, "SaveVideo.png");
            this.imageList1.Images.SetKeyName(49, "AppLauncherLink.png");

            // 
            // btnBusinessData
            // 
            this.btnBusinessData.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnBusinessData, "btnBusinessData");
            this.btnBusinessData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBusinessData.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnBusinessData.Name = "btnBusinessData";
            this.toolTip1.SetToolTip(this.btnBusinessData, resources.GetString("btnBusinessData.ToolTip"));
            this.btnBusinessData.Click += new System.EventHandler(this.btnBusinessData_Click);
            // 
            // sttAnalyze
            // 
            this.sttAnalyze.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            resources.ApplyResources(this.sttAnalyze, "sttAnalyze");
            this.sttAnalyze.Cursor = System.Windows.Forms.Cursors.Hand;
            this.sttAnalyze.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.sttAnalyze.Name = "sttAnalyze";
            this.toolTip1.SetToolTip(this.sttAnalyze, resources.GetString("sttAnalyze.ToolTip"));
            this.sttAnalyze.Click += new System.EventHandler(this.sttAnalyze_Click);
            // 
            // previewSplitter
            // 
            this.previewSplitter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(230)))), ((int)(((byte)(224)))));
            this.previewSplitter.Cursor = System.Windows.Forms.Cursors.HSplit;
            resources.ApplyResources(this.previewSplitter, "previewSplitter");
            this.previewSplitter.Name = "previewSplitter";
            this.previewSplitter.TabStop = false;
            // 
            // btnPreview
            // 
            this.btnPreview.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnPreview, "btnPreview");
            this.btnPreview.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPreview.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnPreview.Name = "btnPreview";
            this.toolTip1.SetToolTip(this.btnPreview, resources.GetString("btnPreview.ToolTip"));
            this.btnPreview.Click += new System.EventHandler(this.menuItemPreview_Click);
            // 
            // btnRequestPB
            // 
            this.btnRequestPB.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnRequestPB, "btnRequestPB");
            this.btnRequestPB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRequestPB.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnRequestPB.Name = "btnRequestPB";
            this.toolTip1.SetToolTip(this.btnRequestPB, resources.GetString("btnRequestPB.ToolTip"));
            this.btnRequestPB.Click += new System.EventHandler(this.menuItemRequestPB_Click);
            // 
            // btnFindAudio
            // 
            this.btnFindAudio.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnFindAudio, "btnFindAudio");
            this.btnFindAudio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnFindAudio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFindAudio.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnFindAudio.Name = "btnFindAudio";
            this.toolTip1.SetToolTip(this.btnFindAudio, resources.GetString("btnFindAudio.ToolTip"));
            this.btnFindAudio.Click += new System.EventHandler(this.btnFindAudio_Click);
            // 
            // btnExtendRetention
            // 
            this.btnExtendRetention.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnExtendRetention, "btnExtendRetention");
            this.btnExtendRetention.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnExtendRetention.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExtendRetention.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnExtendRetention.Name = "btnExtendRetention";
            this.toolTip1.SetToolTip(this.btnExtendRetention, resources.GetString("btnExtendRetention.ToolTip"));
            this.btnExtendRetention.Click += new System.EventHandler(this.btnExtendRetention_Click);
            // 
            // btnViewRetentionRequests
            // 
            this.btnViewRetentionRequests.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnViewRetentionRequests, "btnViewRetentionRequests");
            this.btnViewRetentionRequests.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnViewRetentionRequests.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewRetentionRequests.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnViewRetentionRequests.Name = "btnViewRetentionRequests";
            this.toolTip1.SetToolTip(this.btnViewRetentionRequests, resources.GetString("btnViewRetentionRequests.ToolTip"));
            this.btnViewRetentionRequests.Click += new System.EventHandler(this.btnViewRetentionRequests_Click);
            // 
            // btnCustomerData
            // 
            this.btnCustomerData.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.btnCustomerData, "btnCustomerData");
            this.btnCustomerData.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomerData.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.btnCustomerData.Name = "btnCustomerData";
            this.toolTip1.SetToolTip(this.btnCustomerData, resources.GetString("btnCustomerData.ToolTip"));
            this.btnCustomerData.Click += new System.EventHandler(this.customerData_Click);
            // 
            // styledSendManualAlert
            // 
            this.styledSendManualAlert.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            resources.ApplyResources(this.styledSendManualAlert, "styledSendManualAlert");
            this.styledSendManualAlert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.styledSendManualAlert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.styledSendManualAlert.Metrics = new NiceApplications.WinControls.StretchMetrics(0, 0, 0, 0);
            this.styledSendManualAlert.Name = "styledSendManualAlert";
            this.toolTip1.SetToolTip(this.styledSendManualAlert, resources.GetString("styledSendManualAlert.ToolTip"));
            this.styledSendManualAlert.Click += new System.EventHandler(this.menuItemSendManualAlert_Click);
            // 
            // InteractionResults
            // 
            this.Controls.Add(this.previewSplitter);
            this.Controls.Add(this.callInformation);
            this.Culture = null;
            this.Name = "InteractionResults";
            resources.ApplyResources(this, "$this");
            this.Controls.SetChildIndex(this.graphViewPanel, 0);
            this.Controls.SetChildIndex(this.tabsPanel, 0);
            this.Controls.SetChildIndex(this.blackLinePanel, 0);
            this.Controls.SetChildIndex(this.callInformation, 0);
            this.Controls.SetChildIndex(this.panelAdhoc, 0);
            this.Controls.SetChildIndex(this.previewSplitter, 0);
            this.Controls.SetChildIndex(this.tableViewPanel, 0);
            this.panelAdhoc.ResumeLayout(false);
            this.panelAdhoc.PerformLayout();
            this.tableViewPanel.ResumeLayout(false);
            this.tableViewCommandPanel.ResumeLayout(false);
            this.tableViewCommandPanel.PerformLayout();
            this.graphViewPanel.ResumeLayout(false);
            this.tabsPanel.ResumeLayout(false);
            this.pnlChartSelection.ResumeLayout(false);
            this.pnlGraphCommand.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.movementBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stoptBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.results)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imageRepository)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            this.panelInformation.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.segResults)).EndInit();
            this.ResumeLayout(false);

        }

        private void SaveVideo_Click(object sender, EventArgs e)
        {
            if (doesSelectedElementsIncludeVideo())
            {
                try
                {
                    Application.DoEvents();
                    Cursor.Current = Cursors.WaitCursor;

                    if (callInformation.Visible && callInformationFocused && callInformation.SelectedTab == InteractionDetails.PreviewSelectedMode.Interactions)
                    {
                        // if save from preview succeeded - return
                        // else save the selected interaction from the main grid
                        if (SaveFromPreviewPane())
                            return;
                    }

                    // Get the selected rows
                    LongIdWithSiteAndServerAndUser[] callData;
                    try
                    {
                        callData = GetSelectedVideoElementsWithUser();
                    }
                    catch (QueryPrivilegeException)
                    {
                        return;
                    }

                    // Check if there is any row selected
                    if (callData.Length == 0)
                        return;

                    InteractionsViewerFacade.SaveVideoInteractionsWithSeekEnabled(callData, m_searchMode, LoginUser, SystemAdminServerUrl);
                }
                catch (Exception ex)
                {
                    MessageWriter.WriteError("Failed to Save Calls", ex);
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
            else
                StyledMessageBoxEx.Show(StyledMessageBoxEx.MessageCategory.Information, QueryClientCommonDataEntities.CommonResources.GetString("OPERATION_ONLY_FOR_VIDEO"), null, this, -1);
        }
        #endregion

        private void customerData_Click(object sender, EventArgs e)
        {
            DisplayCustomerData();

        }

        private void menuItemLitigationHold_Click(object sender, EventArgs e)
        {
            btnLitigationHold_Click(sender, e);
        }

        private void save_MouseMove(object sender, MouseEventArgs e)
        {

            if (doesSelectedElementsIncludeEmailWebOrChatOrSms())
            {
                if (save_MouseMove_Mode == 0 || save_MouseMove_Mode == 2)
                {
                    this.toolTip1.SetToolTip(this.save, BaseResources.GetString("SAVE_INTERACTION"));
                    save_MouseMove_Mode = 1;
                }
            }
            else
            {
                if (save_MouseMove_Mode == 0 || save_MouseMove_Mode == 1)
                {
                    this.toolTip1.SetToolTip(this.save, BaseResources.GetString("SAVE_CALLS"));
                    save_MouseMove_Mode = 2;
                }
            }
        }
        private void menuItemExportInteractionId_Click(object sender, EventArgs e)
        {
            this.ExportSelectedIds_Click(sender, e);
        }

        #region Keyboard shortcut for context menu strip 

        public System.Collections.Generic.List<Control> GetAllChildControls(Control Root, Type FilterType = null)
        {
            System.Collections.Generic.List<Control> AllChilds = new System.Collections.Generic.List<Control>();
            foreach (Control ctl in Root.Controls)
            {
                if (FilterType != null)
                {
                    if (ctl.GetType() == FilterType)
                    {
                        AllChilds.Add(ctl);
                    }
                }
                else
                {
                    AllChilds.Add(ctl);
                }
                if (ctl.HasChildren)
                {
                    AllChilds.AddRange(GetAllChildControls(ctl, FilterType));
                }
            }
            return AllChilds;
        }
        private void InteractionResults_KeyDown(object sender, KeyEventArgs e)
        {
           
            //if (e.Control && e.Shift && e.KeyCode == Keys.V)
            //{
            //    if (menuItemCreateCoachingWithEmptyEvaluation.Visible)
            //    {
            //        menuItemCreateCoachingWithEmptyEvaluation.PerformClick();
            //    }
            //}
            //if (e.Control && e.Shift && e.KeyCode == Keys.R)
            //{
            //    if (menuItemCreateCoachingWithEmptyCalibration.Visible)
            //    {
            //        menuItemCreateCoachingWithEmptyCalibration.PerformClick();
            //    }
            //}
            if (e.Control && e.Shift && e.KeyCode == Keys.I)
            {
                if (mnuAddSaveToSavedItems.Visible)
                {
                    mnuAddSaveToSavedItems.PerformClick();
                }
            }
           
        }




        #endregion

        private void SetTabIndex()
        {
            #region Paren 1

            tabsPanel.TabIndex = 0;
            #region Child
            tableView.TabIndex = 0;
            graphView.TabIndex = 1;
            #endregion
            #endregion


            #region Parent 2
            panelAdhoc.TabIndex = 1;
            #endregion

            #region Parent 3
            tableViewPanel.TabIndex = 2;
            #region Child
            tableViewHeaderPanel.TabIndex = 0;
            #region Child
            btnExportAllIds.TabIndex = 0;
            btnSaveAsTable.TabIndex = 1;
            printTable.TabIndex = 2;
            preferences.TabIndex = 3;
            #endregion
            tableViewCommandPanel.TabIndex = 1;
            #region Child
            groupBy.TabIndex = 0;
            //styledSendManualAlert.TabIndex = 1;
            //btnViewRetentionRequests.TabIndex = 2;
            //btnExtendRetention.TabIndex = 3;
            //btnFindAudio.TabIndex = 4;
            //play.TabIndex = 5;
            //btnEvaluateAgent.TabIndex = 6;
            //btnCalibrate.TabIndex = 7;
            //btnOpenEvaluation.TabIndex = 8;
            //btnRequestPB.TabIndex = 9;
            //btncreatePackage.TabIndex = 10;
            //btnCreateNPMPackage.TabIndex = 11;
            //btnCreateClip.TabIndex = 12;
            //btnBusinessData.TabIndex = 13;
            //analyze.TabIndex = 14;
            //btnViewFizzback.TabIndex = 15;
            //btnViewFeedback.TabIndex = 16;
            //btnMarkAsQM.TabIndex = 17;
            //btnCustomerData.TabIndex = 18;
            //send.TabIndex = 19;
            //btnRetrieve.TabIndex = 20;
            //abort.TabIndex = 21;
           
            ////Reverse Order
            //groupBy.TabIndex = 21;
            //styledSendManualAlert.TabIndex = 20;
            //btnViewRetentionRequests.TabIndex = 19;
            //btnExtendRetention.TabIndex = 18;
            //btnFindAudio.TabIndex = 17;
            //play.TabIndex = 16;
            //btnEvaluateAgent.TabIndex = 15;
            //btnCalibrate.TabIndex = 14;
            //btnOpenEvaluation.TabIndex = 13;
            //btnRequestPB.TabIndex = 12;
            //btncreatePackage.TabIndex = 11;
            //btnCreateNPMPackage.TabIndex = 10;
            //btnCreateClip.TabIndex = 9;
            //btnBusinessData.TabIndex = 8;
            //analyze.TabIndex = 7;
            //btnViewFizzback.TabIndex = 6;
            //btnViewFeedback.TabIndex = 5;
            //btnMarkAsQM.TabIndex = 4;
            //btnCustomerData.TabIndex = 3;
            //send.TabIndex = 2;
            //btnRetrieve.TabIndex = 1;
            //abort.TabIndex = 0;
            //int tabInd = 0;
            //groupBy.TabIndex = tabInd++;
            //btnLH.TabIndex = tabInd++;
            //btnUpdateLH.TabIndex = tabInd++;
            //styledSendManualAlert.TabIndex = tabInd++;
            ////Preview.TabIndex=tabInd++;
            //btnViewRetentionRequests.TabIndex = tabInd++;
            //btnExtendRetention.TabIndex = tabInd++;
            //btnFindAudio.TabIndex = tabInd++;
            //play.TabIndex = tabInd++;
            //btnEvaluateAgent.TabIndex = tabInd++;
            //btnCalibrate.TabIndex = tabInd++;
            //btnOpenEvaluation.TabIndex = tabInd++;
            //btnEvaluateCustomer.TabIndex = tabInd++;
            //btnRequestPB.TabIndex = tabInd++;
            //btncreatePackage.TabIndex = tabInd++;
            //btnCreateClip.TabIndex = tabInd++;
            //btnCreateNPMPackage.TabIndex = tabInd++;
            //btnBusinessData.TabIndex = tabInd++;
            //analyze.TabIndex = tabInd++;
            ////createTranscript.TabIndex=tabInd++;
            //btnViewFeedback.TabIndex = tabInd++;
            //btnMarkAsQM.TabIndex = tabInd++;
            ////SaveCall.TabIndex=tabInd++;
            //send.TabIndex = tabInd++;
            //btnRetrieve.TabIndex = tabInd++;
            //abort.TabIndex = tabInd++;
            //btnViewFizzback.TabIndex = tabInd++;
            //btnCustomerData.TabIndex = tabInd++;
            #endregion
            results.TabIndex = 2;
            panelInformation.TabIndex = 3;
            #endregion

            #endregion

    }
}
}