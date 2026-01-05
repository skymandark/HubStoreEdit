using System;
using System.Collections.Generic;
using System.Text;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;

namespace CoreOne.HubStore.Contracts
{
    public interface ILogService : IBaseService<Log>
    {
        ///  <summary>
        ///   Add New Log To Specific Table
        ///  </summary>
        ///  <param name="tableName"></param>
        ///  <param name="oldValue"></param>
        ///  <param name="newValue"></param>
        ///  <param name="referenceId"></param>
        /// TableName,OldValue,NewValue,UserName,MachineName,IpAddress
        ///  <returns>True Or False</returns>
        bool AddLog(string tableName, string oldValue, string newValue,int? referenceId);


        ///  <summary>
        ///   Add New Log To Specific Table
        ///  </summary>
        ///  <param name="tableName"></param>
        ///  <param name="oldValue"></param>
        ///  <param name="newValue"></param>
        /// TableName,OldValue,NewValue,UserName,MachineName,IpAddress
        ///  <returns>True Or False</returns>
        bool AddLog(string tableName, string oldValue, string newValue);

        /// <summary>
        /// Get Log Record By Table Name and Time Period
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns>Log Record</returns>
        List<LogDto> GetLogByDate(string tableName, DateTime fromDate, DateTime toDate);

        /// <summary>
        /// Get Log Record By Table Name, UserName and Time Period
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="userName"></param>
        /// <param name="fromDate"></param>
        /// <param name="toDate"></param>
        /// <returns>Log Record</returns>
        List<LogDto> GetLogByDateAndUser(string tableName, string userName, DateTime fromDate, DateTime toDate);
    }
}
