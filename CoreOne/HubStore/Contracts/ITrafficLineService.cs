using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using CoreOne.HubStore.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CoreOne.HubStore.Contracts
{
    public interface ITrafficLineService : IBaseService<TrafficLine>
    {

        /// <summary>
        /// Get All Traffic Lines
        /// </summary>
        /// <returns></returns>
        IQueryable<TrafficLineDto> GetAllTrafficLines();

        /// <summary>
        /// Get Required Data for Adding or Editing TrafficLine
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        TrafficLineDto GetTrafficLineModel(int id);

        /// <summary>
        /// Add or Edit TrafficLine
        /// </summary>
        /// <param name="trafficLine"></param>
        /// <param name="UserName"></param>
        /// <param name="IPAddress"></param>
        /// <returns></returns>
        SuccessMessageDto Add_EditTrafficLine(TrafficLineDto trafficLine,string UserName,string IPAddress);


    }
}
