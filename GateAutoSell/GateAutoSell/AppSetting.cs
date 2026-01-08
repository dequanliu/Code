using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GateAutoSell
{
    public class AppSetting
    {
        private static readonly string configFile = "settings.json";

        // 配置属性
        public string ApiKey { get; set; }
        public string ApiSecret { get; set; }
        public int CheckInterval { get; set; }
        public bool EnableLogging { get; set; }
        public string LogLevel { get; set; }
        public List<TokenSetting> TokenSettings { get; set; }
        public List<RuleSetting> RuleSettings { get; set; }

        private static AppSetting _instance;
        private static readonly object _lock = new object();

        private AppSetting()
        {
            // 默认值
            CheckInterval = 5;
            EnableLogging = true;
            LogLevel = "Info";
            TokenSettings = new List<TokenSetting>();
            RuleSettings = new List<RuleSetting>();
        }

        public static AppSetting Instance
        {
            get {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        // 第二次检查：防止多个线程等待锁后重复创建实例
                        if (_instance == null)
                        {
                            _instance = new AppSetting();
                        }
                    }
                }
                return _instance;
            }
        }

        public void Load()
        {
            try
            {
                if (File.Exists(configFile))
                {
                    string json = File.ReadAllText(configFile);
                    var settings = JsonConvert.DeserializeObject<AppSetting>(json);

                    this.ApiKey = settings.ApiKey;
                    this.ApiSecret = settings.ApiSecret;
                    this.CheckInterval = settings.CheckInterval;
                    this.EnableLogging = settings.EnableLogging;
                    this.LogLevel = settings.LogLevel;
                    this.TokenSettings = settings.TokenSettings;
                    this.RuleSettings = settings.RuleSettings;

                    Console.WriteLine("配置文件加载成功");
                }
                else
                {
                    Console.WriteLine("配置文件不存在，使用默认配置");
                    Save(); // 创建默认配置文件
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"加载配置文件失败: {ex.Message}");
            }
        }

        // 保存配置文件
        public void Save()
        {
            try
            {
                string json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(configFile, json);
                Console.WriteLine("配置文件保存成功");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"保存配置文件失败: {ex.Message}");
            }
        }

        // 获取特定交易对的设置
        public RuleSetting GetRuleForSymbol(string symbol)
        {
            return RuleSettings?.Find(r => r.Symbol == symbol);
        }

        // 获取特定Token的设置
        public TokenSetting GetTokenSetting(string token)
        {
            return TokenSettings?.Find(t => t.Name == token);
        }

    } 

}

