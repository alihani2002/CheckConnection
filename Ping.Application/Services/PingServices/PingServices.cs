using System.Net.NetworkInformation;
using Ping.Application.Common.Interfaces;
using Ping.Domain.Entities;
using System.Net;
using Microsoft.EntityFrameworkCore;

namespace Ping.Application.Services
{
    public class PingServices : IPingServices
    {
        private readonly IUnitOfWork _unitOfWork;

        public PingServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Get all logs (for all devices).
        /// </summary>
        public async Task<IEnumerable<PingLogs>> GetAllLogsAsync()
        {
            var logs = _unitOfWork.PingsLogs.GetQueryable().Include(p=>p.PingData)
                .OrderByDescending(l => l.StartDate);
            return await Task.FromResult(logs);
        }

        public async Task<IEnumerable<PingData>> GetAllAsync()
        {
            var data = _unitOfWork.PingsData.GetQueryable().Where(x => !x.IsDeleted);
            return await Task.FromResult(data);
        }

        public async Task<PingData?> GetByIdAsync(int id)
        {
            return await _unitOfWork.PingsData.GetByIdAsync(id);
        }

        public async Task<PingData> CreateAsync(PingData entity)
        {
            entity.CreatedOn = DateTime.Now;
            await _unitOfWork.PingsData.AddAsync(entity);
            _unitOfWork.Complete();
            return entity;
        }

        public async Task<bool> UpdateAsync(PingData entity)
        {
            var existing = await _unitOfWork.PingsData.GetByIdAsync(entity.Id);
            if (existing == null) return false;

            existing.Name = entity.Name;
            existing.IPAddress = entity.IPAddress;
            existing.LastUpdatedOn = DateTime.Now;

            _unitOfWork.PingsData.Update(existing);
            _unitOfWork.Complete();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _unitOfWork.PingsData.GetByIdAsync(id);
            if (existing == null) return false;

            existing.IsDeleted = true;
            _unitOfWork.PingsData.Update(existing);
            _unitOfWork.Complete();
            return true;
        }

        /// <summary>
        /// Checks the network connectivity for all PingData records and updates their connection status.
        /// </summary>
        /// <remarks>
        /// Uses the built-in System.Net.NetworkInformation.Ping class to send an ICMP echo request
        /// to each stored IP address. Marks IsConnected as true if the ping succeeds, otherwise false.
        /// </remarks>
        public async Task CheckAndUpdateAllAsync()
        {
            var allData = _unitOfWork.PingsData.GetQueryable()
                .Where(x => !x.IsDeleted)
                .ToList();

            foreach (var data in allData)
            {
                bool wasConnected = data.IsConnected;
                bool isNowConnected = false;
                long? responseTime = null;

                try
                {
                    // ✅ استخدم PingUsingCommandAsync للتحقق بنفس دقة CMD
                    //(bool reachable, long? time) = await PingUsingCommandAsync(data.IPAddress ?? "");
                    (bool reachable, long? time) = await TcpPingAsync(data.IPAddress ?? "", data.Port);
                    isNowConnected = reachable;
                    responseTime = time;
                }
                catch
                {
                    isNowConnected = false;
                }

                // ✅ تحديث البيانات
                data.IsConnected = isNowConnected;
                data.LastCheckedOn = DateTime.Now;
                data.LastResponseTimeMs = responseTime;
                _unitOfWork.PingsData.Update(data);

                // ====== منطق التسجيل في اللوج ======
                if (wasConnected && !isNowConnected)
                {
                    var openLog = _unitOfWork.PingsLogs.GetQueryable()
                        .FirstOrDefault(l => l.PingDataId == data.Id && l.EndDate == null);

                    if (openLog == null)
                    {
                        var log = new PingLogs
                        {
                            PingDataId = data.Id,
                            StartDate = DateTime.Now,
                            CreatedOn = DateTime.Now,
                        };
                        await _unitOfWork.PingsLogs.AddAsync(log);
                    }
                }
                else if (!wasConnected && isNowConnected)
                {
                    var openLog = _unitOfWork.PingsLogs.GetQueryable()
                        .Where(l => l.PingDataId == data.Id && l.EndDate == null)
                        .OrderByDescending(l => l.StartDate)
                        .FirstOrDefault();

                    if (openLog != null)
                    {
                        openLog.EndDate = DateTime.Now;
                        openLog.LastUpdatedOn = DateTime.Now;
                        _unitOfWork.PingsLogs.Update(openLog);
                    }
                }
            }

            _unitOfWork.Complete();
        }


        //// 🔹 تنفيذ Ping من CMD فعليًا وقراءة النتيجة
        //private async Task<(bool Success, long? ResponseTime)> PingUsingCommandAsync(string ipAddress)
        //{
        //    try
        //    {
        //        using (var process = new System.Diagnostics.Process())
        //        {
        //            process.StartInfo.FileName = "ping";
        //            process.StartInfo.Arguments = $"-n 1 -w 2000 {ipAddress}";
        //            process.StartInfo.RedirectStandardOutput = true;
        //            process.StartInfo.UseShellExecute = false;
        //            process.StartInfo.CreateNoWindow = true;

        //            process.Start();
        //            string output = await process.StandardOutput.ReadToEndAsync();
        //            process.WaitForExit();

        //            // ✅ تحليل الناتج بالضبط مثل CMD
        //            if (output.Contains("Request timed out") ||
        //                output.Contains("Destination host unreachable") ||
        //                output.Contains("could not find host"))
        //            {
        //                return (false, null);
        //            }

        //            // 🔍 استخراج زمن الاستجابة (مثال: time=23ms أو time<1ms)
        //            var match = System.Text.RegularExpressions.Regex.Match(output, @"time[=<]\s*(\d+)\s*ms");
        //            long? time = match.Success && long.TryParse(match.Groups[1].Value, out long t) ? t : null;

        //            // ✅ ping في ويندوز يرجع ExitCode = 0 عند النجاح
        //            bool success = process.ExitCode == 0 && output.Contains("TTL=");
        //            return (success, time);
        //        }
        //    }
        //    catch
        //    {
        //        return (false, null);
        //    }
        //}

        private async Task<(bool Success, long? ResponseTime)> TcpPingAsync(string ipAddress, int port)
        {
            try
            {
                var stopwatch = new System.Diagnostics.Stopwatch();

                using (var client = new System.Net.Sockets.TcpClient())
                {
                    stopwatch.Start();

                    var connectTask = client.ConnectAsync(ipAddress, port);
                    var timeoutTask = Task.Delay(2000); // 2-second timeout

                    var completed = await Task.WhenAny(connectTask, timeoutTask);
                    stopwatch.Stop();

                    if (completed == timeoutTask || !client.Connected)
                        return (false, null);

                    return (true, stopwatch.ElapsedMilliseconds);
                }
            }
            catch
            {
                return (false, null);
            }
        }



    }
}