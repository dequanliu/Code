using System;
using System.Collections.Generic;

namespace GateAutoSell
{
    public class ConfigManager
    {
        // 显示配置菜单
        public static void ShowConfigMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== 配置管理菜单 ===");
                Console.WriteLine("1. 查看当前配置");
                Console.WriteLine("2. 修改API密钥");
                Console.WriteLine("3. 修改监控间隔");
                Console.WriteLine("4. 管理交易对");
                Console.WriteLine("5. 管理卖出规则");
                Console.WriteLine("6. 重置所有配置");
                Console.WriteLine("7. 保存并返回主菜单");
                Console.WriteLine("0. 返回主菜单（不保存）");
                Console.WriteLine("==================");
                Console.Write("请选择: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowCurrentConfig();
                        break;
                    case "2":
                        ModifyApiConfig();
                        break;
                    case "3":
                        ModifyInterval();
                        break;
                    case "4":
                        ManageTokens();
                        break;
                    case "5":
                        ManageRules();
                        break;
                    case "6":
                        ResetConfig();
                        break;
                    case "7":
                        AppSetting.Instance.Save();
                        Console.WriteLine("配置已保存");
                        Console.ReadKey();
                        return;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("无效选择");
                        break;
                }

                Console.WriteLine("\n按任意键继续...");
                Console.ReadKey();
            }
        }

        private static void ShowCurrentConfig()
        {
            var settings = AppSetting.Instance;

            Console.WriteLine("\n=== 当前配置 ===");
            //Console.WriteLine($"API Key: {MaskString(settings.ApiKey)}");
            //Console.WriteLine($"API Secret: {MaskString(settings.ApiSecret)}");
            Console.WriteLine($"API Key: {(settings.ApiKey)}");
            Console.WriteLine($"API Secret: {(settings.ApiSecret)}");
            Console.WriteLine($"检查间隔: {settings.CheckInterval} 秒");
            Console.WriteLine($"日志级别: {settings.LogLevel}");

            Console.WriteLine("\n=== 交易对设置 ===");
            foreach (var token in settings.TokenSettings)
            {
                Console.WriteLine($"{token.Name}: 启用={token.Enabled}, 最小={token.MinAmount}, 最大={token.MaxAmount}");
            }

            Console.WriteLine("\n=== 卖出规则 ===");
            foreach (var rule in settings.RuleSettings)
            {
                Console.WriteLine($"{rule.Symbol}: 价格下限={rule.PriceLimit}, 最小数量={rule.MinAmount}, 自动卖出={rule.EnableAutoSell}");
            }
        }

        //隐藏字符串中间部分
        private static string MaskString(string input, int visibleChars = 4)
        {
            if (string.IsNullOrEmpty(input) || input.Length <= visibleChars)
                return "******";

            return input.Substring(0, visibleChars) + new string('*', input.Length - visibleChars);
        }

        private static void ModifyApiConfig()
        {
            Console.Write("\n请输入新的API Key: ");
            string apiKey = Console.ReadLine();

            Console.Write("请输入新的API Secret: ");
            string apiSecret = Console.ReadLine();

            if (!string.IsNullOrEmpty(apiKey) && !string.IsNullOrEmpty(apiSecret))
            {
                AppSetting.Instance.ApiKey = apiKey;
                AppSetting.Instance.ApiSecret = apiSecret;
                Console.WriteLine("API配置已更新");
            }
            else
            {
                Console.WriteLine("API Key和Secret不能为空");
            }
        }

        private static void ModifyInterval()
        {
            Console.Write("\n请输入新的检查间隔(秒): ");
            if (int.TryParse(Console.ReadLine(), out int interval) && interval > 0)
            {
                AppSetting.Instance.CheckInterval = interval;
                Console.WriteLine($"检查间隔已设置为 {interval} 秒");
            }
            else
            {
                Console.WriteLine("无效的间隔时间");
            }
        }

        private static void ManageTokens()
        {
            Console.WriteLine("\n=== 管理交易对 ===");
            Console.WriteLine("1. 添加交易对");
            Console.WriteLine("2. 删除交易对");
            Console.WriteLine("3. 修改交易对设置");

            string choice = Console.ReadLine();
            var settings = AppSetting.Instance;

            switch (choice)
            {
                case "1":
                    Console.Write("输入交易对名称 (如 BTC): ");
                    string tokenName = Console.ReadLine().ToUpper();

                    if (!string.IsNullOrEmpty(tokenName))
                    {
                        Console.Write("最小交易数量: ");
                        decimal.TryParse(Console.ReadLine(), out decimal minAmount);

                        Console.Write("最大交易数量: ");
                        decimal.TryParse(Console.ReadLine(), out decimal maxAmount);

                        settings.TokenSettings.Add(new TokenSetting
                        {
                            Name = tokenName,
                            MinAmount = minAmount,
                            MaxAmount = maxAmount
                        });
                        Console.WriteLine($"交易对 {tokenName} 已添加");
                    }
                    break;

                case "2":
                    Console.WriteLine("\n=== 当前交易对列表 ===");
                    if (settings.TokenSettings.Count == 0)
                    {
                        Console.WriteLine("暂无交易对");
                    }
                    else
                    {
                        for (int i = 0; i < settings.TokenSettings.Count; i++)
                        {
                            var t = settings.TokenSettings[i];
                            Console.WriteLine($"{i + 1}. {t.Name}  最小={t.MinAmount} 最大={t.MaxAmount}");
                        }
                    }
                    Console.Write("\n输入要删除的交易对名称: ");
                    string delName = Console.ReadLine().ToUpper();
                    var tokenToRemove = settings.TokenSettings.Find(t => t.Name == delName);
                    if (tokenToRemove != null)
                    {
                        settings.TokenSettings.Remove(tokenToRemove);
                        Console.WriteLine($"交易对 {delName} 已删除");
                    }
                    else
                    {
                        Console.WriteLine("未找到该交易对");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n=== 当前交易对列表 ===");
                    if (settings.TokenSettings.Count == 0)
                    {
                        Console.WriteLine("暂无交易对");
                    }
                    else
                    {
                        for (int i = 0; i < settings.TokenSettings.Count; i++)
                        {
                            var t = settings.TokenSettings[i];
                            Console.WriteLine($"{i + 1}. {t.Name}  最小={t.MinAmount} 最大={t.MaxAmount}");
                        }
                    }
                    Console.Write("输入要修改的交易对名称: ");
                    string modifyName = Console.ReadLine().ToUpper();
                    var tokenToModify = settings.TokenSettings.Find(t => t.Name == modifyName);
                    if (tokenToModify != null)
                    {
                        Console.Write($"当前最小数量: {tokenToModify.MinAmount}，新值 (留空跳过): ");
                        string minInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(minInput) && decimal.TryParse(minInput, out decimal newMin))
                            tokenToModify.MinAmount = newMin;

                        Console.Write($"当前最大数量: {tokenToModify.MaxAmount}，新值 (留空跳过): ");
                        string maxInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(maxInput) && decimal.TryParse(maxInput, out decimal newMax))
                            tokenToModify.MaxAmount = newMax;

                        Console.WriteLine($"交易对 {modifyName} 已更新");
                    }
                    else
                    {
                        Console.WriteLine("未找到该交易对");
                    }
                    break;
            }
        }

        private static void ManageRules()
        {
            Console.WriteLine("\n=== 管理卖出规则 ===");
            Console.WriteLine("1. 添加卖出规则");
            Console.WriteLine("2. 修改卖出规则");
            Console.WriteLine("3. 删除卖出规则");

            string choice = Console.ReadLine();
            var settings = AppSetting.Instance;

            switch (choice)
            {
                case "1":
                    Console.Write("输入交易对符号 (如 BTC_USDT): ");
                    string symbol = Console.ReadLine().ToUpper();

                    Console.Write("价格下限: ");
                    decimal.TryParse(Console.ReadLine(), out decimal priceLimit);

                    Console.Write("最小卖出数量: ");
                    decimal.TryParse(Console.ReadLine(), out decimal minAmount);

                    Console.Write("启用自动卖出 (Y/N): ");
                    bool enableAutoSell = Console.ReadLine().ToUpper() == "Y";

                    settings.RuleSettings.Add(new RuleSetting
                    {
                        Symbol = symbol,
                        PriceLimit = priceLimit,
                        MinAmount = minAmount,
                        EnableAutoSell = enableAutoSell
                    });
                    Console.WriteLine($"卖出规则 {symbol} 已添加");
                    break;
                case "2":
                    Console.WriteLine("\n=== 当前卖出规则列表 ===");
                    if (settings.RuleSettings.Count == 0)
                    {
                        Console.WriteLine("暂无卖出规则");
                    }
                    else
                    {
                        for (int i = 0; i < settings.RuleSettings.Count; i++)
                        {
                            var r = settings.RuleSettings[i];
                            Console.WriteLine($"{i + 1}. {r.Symbol}  价格下限={r.PriceLimit} 最小={r.MinAmount} 自动={r.EnableAutoSell}");
                        }
                    }
                    Console.Write("输入要修改的交易对符号 (如 BTC_USDT): ");
                    string modifySymbol = Console.ReadLine().ToUpper();
                    var ruleToModify = settings.RuleSettings.Find(r => r.Symbol == modifySymbol);
                    if (ruleToModify != null)
                    {
                        Console.Write($"当前价格下限: {ruleToModify.PriceLimit}，新值 (留空跳过): ");
                        string priceInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(priceInput) && decimal.TryParse(priceInput, out decimal newPriceLimit))
                            ruleToModify.PriceLimit = newPriceLimit;

                        Console.Write($"当前最小卖出数量: {ruleToModify.MinAmount}，新值 (留空跳过): ");
                        string amountInput = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(amountInput) && decimal.TryParse(amountInput, out decimal newMinAmount))
                            ruleToModify.MinAmount = newMinAmount;

                        Console.Write($"当前自动卖出状态: {(ruleToModify.EnableAutoSell ? "启用" : "禁用")}，是否切换 (Y/N，留空跳过): ");
                        string toggleInput = Console.ReadLine().ToUpper();
                        if (toggleInput == "Y")
                            ruleToModify.EnableAutoSell = !ruleToModify.EnableAutoSell;

                        Console.WriteLine($"卖出规则 {modifySymbol} 已更新");
                    }
                    else
                    {
                        Console.WriteLine("未找到该卖出规则");
                    }
                    break;

                case "3":
                    Console.WriteLine("\n=== 当前卖出规则列表 ===");
                    if (settings.RuleSettings.Count == 0)
                    {
                        Console.WriteLine("暂无卖出规则");
                    }
                    else
                    {
                        for (int i = 0; i < settings.RuleSettings.Count; i++)
                        {
                            var r = settings.RuleSettings[i];
                            Console.WriteLine($"{i + 1}. {r.Symbol}  价格下限={r.PriceLimit} 最小={r.MinAmount} 自动={r.EnableAutoSell}");
                        }
                    }
                    Console.Write("输入要删除的交易对符号 (如 BTC_USDT): ");
                    string deleteSymbol = Console.ReadLine().ToUpper();
                    var ruleToDelete = settings.RuleSettings.Find(r => r.Symbol == deleteSymbol);
                    if (ruleToDelete != null)
                    {
                        settings.RuleSettings.Remove(ruleToDelete);
                        Console.WriteLine($"卖出规则 {deleteSymbol} 已删除");
                    }
                    else
                    {
                        Console.WriteLine("未找到该卖出规则");
                    }
                    break;
            }
        }

        private static void ResetConfig()
        {
            Console.Write("\n确定要重置所有配置吗？(Y/N): ");
            if (Console.ReadLine().ToUpper() == "Y")
            {
                AppSetting.Instance.ApiKey = "";
                AppSetting.Instance.ApiSecret = "";
                AppSetting.Instance.CheckInterval = 5;
                AppSetting.Instance.TokenSettings.Clear();
                AppSetting.Instance.RuleSettings.Clear();
                Console.WriteLine("配置已重置为默认值");
            }
        }
    }
}