using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GateAutoSell
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Gate.IO 主动卖出机器人";

            // 加载配置文件
            AppSetting.Instance.Load();

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Gate.IO 主动卖出机器人 ===");
                Console.WriteLine("1. 启动监控");
                Console.WriteLine("2. 配置管理");
                Console.WriteLine("3. 退出程序");
                Console.WriteLine("==============================");
                Console.Write("请选择: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        StartMonitoring();
                        break;
                    case "2":
                        ConfigManager.ShowConfigMenu();
                        break;
                    case "3":
                        running = false;
                        Console.WriteLine("感谢使用，再见！");
                        break;
                    default:
                        Console.WriteLine("无效选择");
                        break;
                }
            }
        }

        static void StartMonitoring()
        {
            var settings = AppSetting.Instance;

            if (string.IsNullOrEmpty(settings.ApiKey) || string.IsNullOrEmpty(settings.ApiSecret))
            {
                Console.WriteLine("请先配置API密钥！");
                Console.ReadKey();
                return;
            }

            Console.WriteLine($"\n开始监控 {settings.RuleSettings.Count} 个交易对...");
            Console.WriteLine($"检查间隔: {settings.CheckInterval}秒");
            Console.WriteLine("按Enter键停止监控，按其他任意键暂停/继续...");

            // 创建监控器实例
            var monitor = new TokenMonitor();
            monitor.Start();
            bool paused = false;

            // 循环等待用户按键
            while (true)
            {
                var key = Console.ReadKey(true); // 不显示按键

                if (key.Key == ConsoleKey.Enter)
                {
                    // 按Enter键停止监控
                    Console.WriteLine("停止监控...");
                    monitor.Stop();
                    break;
                }
                else
                {
                    // 按其他键暂停/继续
                    if (paused)
                    {
                        monitor.Resume();
                        paused = false;
                    }
                    else
                    {
                        monitor.Pause();
                        paused = true;
                    }
                }
            }

            Console.WriteLine("监控已停止");
        }
    }
}
