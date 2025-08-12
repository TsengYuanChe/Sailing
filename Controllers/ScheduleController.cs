using Microsoft.AspNetCore.Mvc;
using SailingMvc.Models;

namespace SailingMvc.Controllers
{
    public class SchedulesController : Controller
    {
        public IActionResult Index()
        {
            // 模擬資料（之後改成 MSSQL 讀取）
            var schedules = new List<SailingSchedule>
            {
                new() { DepartTime="10:00", ShipName="太吉之星", Pier="B1", ETA="11:20",
                        Comfort="大力搖晃", Wind="風力7級", Wave="浪高1.8m", Weather="雨", Temp="26~28℃",
                        Visibility="1KM", Status="可能停航" },
                new() { DepartTime="12:00", ShipName="凱旋8號", Pier="F2", ETA="13:00",
                        Comfort="搖晃", Wind="風力5級", Wave="浪高1.5m", Weather="雨", Temp="26~28℃",
                        Visibility="3KM", Status="開航" },
                new() { DepartTime="14:00", ShipName="藍鵲輪", Pier="B1", ETA="15:00",
                        Comfort="些微搖晃", Wind="風力4級", Wave="浪高1m", Weather="晴", Temp="26~28℃",
                        Visibility="5KM", Status="開航" }
            };

            return View(schedules);
        }
    }
}