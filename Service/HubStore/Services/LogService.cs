using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreOne;
using CoreOne.HubStore.Contracts;
using CoreOne.HubStore.Domain;
using CoreOne.HubStore.Dtos;
using Microsoft.AspNetCore.Http;

namespace Service.HubStore.Services
{
    public class LogService : BaseService<Log>, ILogService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(IRepository<Log> repository, IHttpContextAccessor httpContextAccessor) : base(repository)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool AddLog(string tableName, string oldValue, string newValue)
        {
            var ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            var machineName = Environment.MachineName;
            _httpContextAccessor.HttpContext.Session.TryGetValue("UserName", out var user);
            var userName = Encoding.UTF8.GetString(user);
            try
            {
                var newLog = new Log()
                {
                    BaseId = _repository.GetMaxId(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    TableName = tableName,
                    UserName = userName,
                    IpAddress = ipAddress,
                    MachineName = machineName,
                    ActionDate = DateTime.Now,
                    ActionType = oldValue == null ? "I" : newValue == null ? "D" : "U",
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";", "MachineName=", machineName, ";"),
                    Hide = false,
                    Notes = oldValue == null ? "تسجيل جديد" : newValue == null ? "حذف" : "تحديث بيانات"
                };
                _repository.Insert(newLog);
                _repository.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public bool AddLog(string tableName, string oldValue, string newValue, int? referenceId)
        {
            var ipAddress = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString();
            var machineName = Environment.MachineName;
            _httpContextAccessor.HttpContext.Session.TryGetValue("UserName", out var user);
            var userName = Encoding.UTF8.GetString(user);

            try
            {
                var newLog = new Log()
                {
                    BaseId = _repository.GetMaxId(),
                    OldValue = oldValue,
                    NewValue = newValue,
                    TableName = tableName,
                    UserName = userName,
                    IpAddress = ipAddress,
                    MachineName = machineName,
                    ActionDate = DateTime.Now,
                    ActionType = oldValue == null ? "I" : newValue == null ? "D" : "U",
                    UserDesc = String.Concat("User=", userName, ";", "IPAddress=", ipAddress, ";", "MachineName=", machineName, ";"),
                    Hide = false,
                    Notes = oldValue == null ? "تسجيل جديد" : newValue == null ? "حذف" : "تحديث بيانات",
                    ReferenceId = referenceId
                };
                _repository.Insert(newLog);
                _repository.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        public List<LogDto> GetLogByDate(string tableName, DateTime fromDate, DateTime toDate)
        {
            return _repository
                .FindBy(x => x.TableName == tableName && x.ActionDate >= fromDate && x.ActionDate <= toDate)
                .Select(x => new LogDto
                {
                    BaseId = x.BaseId,
                    OldValue = x.OldValue,
                    NewValue = x.NewValue,
                    UserName = x.UserName,
                    TableName = x.TableName,
                    MachineName = x.MachineName,
                    ActionDate = x.ActionDate.GetValueOrDefault(),
                    IpAddress = x.IpAddress
                }).ToList();
        }

        public List<LogDto> GetLogByDateAndUser(string tableName, string userName, DateTime fromDate, DateTime toDate)
        {
            return _repository
                .FindBy(x => x.TableName == tableName && x.UserName == userName && x.ActionDate >= fromDate && x.ActionDate <= toDate)
                .Select(x => new LogDto
                {
                    BaseId = x.BaseId,
                    OldValue = x.OldValue,
                    NewValue = x.NewValue,
                    UserName = x.UserName,
                    TableName = x.TableName,
                    MachineName = x.MachineName,
                    ActionDate = x.ActionDate.GetValueOrDefault(),
                    IpAddress = x.IpAddress
                }).ToList();
        }
    }
}
