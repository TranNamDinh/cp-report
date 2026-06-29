using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Common.Constants
{
    public class CommunicationUserConsts
    {

        public const int MinNameLength = 0;
        public const int MaxNameLength = 255;

        public const int MinPhoneLength = 0;
        public const int MaxPhoneLength = 20;

        public const int MinZaloChatIDLength = 0;
        public const int MaxZaloChatIDLength = 20;

        public const int MinEmailLength = 0;
        public const int MaxEmailLength = 255;

        public const int MinFacebookIDLength = 0;
        public const int MaxFacebookIDLength = 40;

        public const int MinMemberCodeLength = 0;
        public const int MaxMemberCodeLength = 40;

        public const int MinCommunicationLanguageLength = 0;
        public const int MaxCommunicationLanguageLength = 40;


        public const int MinOutletCodeLength = 0;
        public const int MaxOutletCodeLength = 40;

        public const int MinParam1Length = 0;
        public const int MaxParam1Length = 255;

        public const int MinParam2Length = 0;
        public const int MaxParam2Length = 255;

        public const int MinParam3Length = 0;
        public const int MaxParam3Length = 255;

        public const int MinParam4Length = 0;
        public const int MaxParam4Length = 255;

        public const int MinParam5Length = 0;
        public const int MaxParam5Length = 255;

    }

    public class CommunicationSystemTriggerEventConsts
    {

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
