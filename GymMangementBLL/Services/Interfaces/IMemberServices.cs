using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.ViewModels.MemberViewModels;

namespace GymMangementBLL.Services.Interfaces
{
    public interface IMemberServices
    {
        IEnumerable<MemberViewModel> GetAllMembers();
        bool CreateMember(CreateMemberViewModel createdMember);
        MemberViewModel? GetMemberDetails(int MemberId);
        HealthRecordViewModel? GeMembertHealthRecordDetails(int MemberId);
        MemberToUpdateViewModel? GetMemberToUpdate(int MemberId);
        bool MemberUpdateDetails(MemberToUpdateViewModel UpdatedMember, int Id);
        bool RemoveMemberDeatils(int MemberId);
    }
}