using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using AutoMapper.Execution;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.AnalyticsViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;

namespace GymMangementBLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsServices
    {
        private readonly IUnitOfWork unitOfWork;
        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;

        }
        public AnalyticsViewModel GetAnalyticsData()
        {
            var Sessions = unitOfWork.GenericRepository<Session>().GetAll();
            return new AnalyticsViewModel
            {
                ActiveMembers = unitOfWork.GenericRepository<Membership>().GetAll(X => X.Status == "Active").Count(),
                TotalMembers = unitOfWork.GenericRepository<Membership>().GetAll().Count(),
                TotalTrainers = unitOfWork.GenericRepository<Trainer>().GetAll().Count(),
                UpcomingSessions = Sessions.Count(s => s.StartAt > DateTime.Now),
                OngoingSessions = Sessions.Count(s => s.StartAt <= DateTime.Now && s.EndAt >= DateTime.Now),
                CompletedSessions = Sessions.Count(s => s.EndAt < DateTime.Now)
            };
        }
    }
}