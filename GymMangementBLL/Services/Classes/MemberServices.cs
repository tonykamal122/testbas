using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;
using System.Threading.Tasks;
using AutoMapper;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.MemberViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.VisualBasic;

namespace GymMangementBLL.Services.Classes
{
    public class MemberServices : IMemberServices
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public MemberServices(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public bool CreateMember(CreateMemberViewModel createdMember)
        {
            try
            {
                if (IsEmailExists(createdMember.Email) || IsPhoneExists(createdMember.Phone)) return false;

                var member = mapper.Map<Member>(createdMember);
                unitOfWork.GenericRepository<Member>().Add(member);
                return unitOfWork.SaveChanges() > 0;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        public HealthRecordViewModel? GeMembertHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord = unitOfWork.GenericRepository<HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord is null) return null;
            var MappedHealthRecord = mapper.Map<HealthRecordViewModel>(MemberHealthRecord);
            return MappedHealthRecord;
        }

        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = unitOfWork.GenericRepository<Member>().GetAll();
            if (Members is null || !Members.Any()) return [];
            var MappedMembers = mapper.Map<IEnumerable<MemberViewModel>>(Members);
            return MappedMembers;
        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var member = unitOfWork.GenericRepository<Member>().GetById(MemberId);
            if (member is null) return null;

            var viewModel = mapper.Map<MemberViewModel>(member);

            var activeMembership = unitOfWork.GenericRepository<Membership>()
                .GetAll(m => m.MemberId == MemberId && m.Status == "Active")
                .FirstOrDefault();

            if (activeMembership is not null)
            {
                viewModel.MembershipStartDate = activeMembership.CreatedAt.ToShortDateString();
                viewModel.MembershipEndDate = activeMembership.EndDate.ToShortDateString();
                viewModel.PlanName = unitOfWork.GenericRepository<Plan>().GetById(activeMembership.PlanId)?.Name;
            }
            return viewModel;
        }


        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var Member = unitOfWork.GenericRepository<Member>().GetById(MemberId);
            if (Member is null) return null;
            var MappedMember = mapper.Map<MemberToUpdateViewModel>(Member);
            return MappedMember;
        }

        public bool MemberUpdateDetails(MemberToUpdateViewModel UpdatedMember, int Id)
        {
            try
            {
                var Email = unitOfWork.GenericRepository<Member>().GetAll(M => M.Email == UpdatedMember.Email && M.Id != Id).Any();
                var Phone = unitOfWork.GenericRepository<Member>().GetAll(M => M.Phone == UpdatedMember.Phone && M.Id != Id).Any();
                if (Email || Phone)
                    return false;

                var MemberToUpdate = unitOfWork.GenericRepository<Member>().GetById(Id);
                if (MemberToUpdate is null)
                    return false;

                mapper.Map(UpdatedMember, MemberToUpdate);

                unitOfWork.GenericRepository<Member>().Update(MemberToUpdate);
                return unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        public bool IsEmailExists(string email) => unitOfWork.GenericRepository<Member>().GetAll(M => M.Email == email).Any();
        public bool IsPhoneExists(string phone) => unitOfWork.GenericRepository<Member>().GetAll(M => M.Email == phone).Any();

        public bool RemoveMemberDeatils(int MemberId)
        {
            var Member = unitOfWork.GenericRepository<Member>().GetById(MemberId);
            if (Member is null) return false;

            var SessionsIds = unitOfWork.GenericRepository<MemberSession>().GetAll(X => X.MemberId == MemberId).Select(it => it.SessionId);
            var HasFutureSessions = unitOfWork.GenericRepository<Session>().GetAll(it => SessionsIds.Contains(it.Id) && it.StartAt > DateTime.Now).Any();
            if (HasFutureSessions) return false;
            var Memberships = unitOfWork.GenericRepository<Membership>().GetAll(x => x.MemberId == MemberId);
            try
            {
                if (Memberships.Any())
                {
                    foreach (var item in Memberships)
                    {
                        unitOfWork.GenericRepository<Membership>().Delete(item);
                    }
                }
                unitOfWork.GenericRepository<Member>().Delete(MemberId);
                return unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}