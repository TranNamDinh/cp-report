namespace CP.Report.Domain.Shared.Consts
{
    public class CommunicationSystemTriggerEventConsts
    {

        //public const string Birthday = "Birthday";

        //public const string UpdateChatID = "UpdateChatID";

        //public const string VisitBeatPlan = "VisitBeatPlan";

        //public const string AddGameTicket = "AddGameTicket";

        //public const string AchieveRevenueTarget = "AchieveRevenueTarget";

        //public const string NotReachedSalesTargets = "NotReachedSalesTargets";

        //public const string UpgradeRank = "UpgradeRank";

        public const string CheckOut = "CheckOut";
        public const string AchieveRankTarget = "AchieveRankTarget";
        public const string AnniversaryDate = "AnniversaryDate";
        public const string RequestApprovedRejected = "RequestApprovedRejected";
        public const string SellOutPolicyError = "SellOutPolicyError";
        public const string CheckIn = "CheckIn";
        public const string RequestAssign = "RequestAssign";
        public const string RequestApprovedRejectedToMemberCode = "RequestApprovedRejectedToMemberCode";
        public const string MemberAccountApprove = "MemberAccountApprove";
        public const string ChallengeApprovedRejectedToMember = "ChallengeApprovedRejectedToMember";
        public const string RequestProfileApprovedRejected = "RequestProfileApprovedRejected";
        public const string RegisterWarranty = "RegisterWarranty";

        public List<string> ToList()
        {
            return typeof(CommunicationSystemTriggerEventConsts).GetFields().Select(s => s.GetValue(s).ToString()).ToList();
        }

    }
}
