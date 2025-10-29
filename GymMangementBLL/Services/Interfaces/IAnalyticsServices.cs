using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GymMangementBLL.ViewModels.AnalyticsViewModels;

namespace GymMangementBLL.Services.Interfaces
{
    public interface IAnalyticsServices
    {
        AnalyticsViewModel GetAnalyticsData();
    }
}