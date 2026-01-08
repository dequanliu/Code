using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using Newtonsoft.Json;

namespace GateAutoSell
{
    public class TokenMonitor
    {
        private static readonly HttpClient client = new HttpClient();
        private static readonly AppSetting _settings = AppSetting.Instance;
        private bool _isPaused = false;
        private readonly object _pauseLock = new object();
        private Timer _monitoringTimer;
        private List<Task> _monitoringTasks;

        public TokenMonitor()
        {
            _monitoringTasks = new List<Task>();
        }

        public void Start()
        {
            Console.WriteLine($"开始监控 {_settings.RuleSettings.Count} 个交易对");

            _monitoringTimer = new Timer(async _ =>
            {
                await MonitorAllTokens();
            }, null, 0, _settings.CheckInterval * 1000);
        }

        public void Stop()
        {
            _monitoringTimer?.Dispose();
            Task.WaitAll(_monitoringTasks.ToArray());
            Console.WriteLine("监控已停止");
        }
        public void Pause()
        {
            lock (_pauseLock)
            {
                if (!_isPaused)
                {
                    _monitoringTimer?.Change(Timeout.Infinite, 0);
                    _isPaused = true;
                    Console.WriteLine("监控已暂停");
                }
            }
        }

        public void Resume()
        {
            lock (_pauseLock)
            {
                if (_isPaused)
                {
                    _monitoringTimer?.Change(0, _settings.CheckInterval * 1000);
                    _isPaused = false;
                    Console.WriteLine("监控已恢复");
                }
            }
        }

        private async Task MonitorAllTokens()
        {
            foreach (var rule in _settings.RuleSettings)
            {
                if (rule.EnableAutoSell)
                {
                    await CheckAndSell(rule);
                }
            }
        }

        private async Task CheckAndSell(RuleSetting rule)
        {
            try
            {
                // 实现检测和卖出逻辑
                Console.WriteLine($"[{DateTime.Now}] 检查 {rule.Symbol} ...");
                // 获取订单簿
                var orderBook = await GetOrderBook(rule.Symbol);
                if (orderBook == null || orderBook.bids == null || orderBook.bids.Count == 0)
                {
                    Console.WriteLine($"[{DateTime.Now}] 未获取到买单数据");
                    return;
                }

                // 查找符合条件的买单
                foreach (var bid in orderBook.bids)
                {
                    decimal price = decimal.Parse(bid[0]);
                    decimal amount = decimal.Parse(bid[1]);

                    if (price >= rule.PriceLimit && amount > 0)
                    {
                        Console.WriteLine($"[{DateTime.Now}] 发现符合条件的买单: 价格={price}, 数量={amount}");

                        // 获取账户余额
                        var balances = await GetBalances();
                        string baseCurrency = rule.Symbol.Split('_')[0];

                        if (balances.ContainsKey(baseCurrency.ToLower()) &&
                            balances[baseCurrency.ToLower()] >= amount)
                        {
                            // 执行卖出
                            bool success = await CreateSellOrder(rule.Symbol, amount.ToString(), price.ToString());
                            if (success)
                            {
                                Console.WriteLine($"[{DateTime.Now}] 成功卖出 {amount} {baseCurrency} @ {price}");
                            }
                            else
                            {
                                Console.WriteLine($"[{DateTime.Now}] 卖出失败");
                            }
                        }
                        else
                        {
                            Console.WriteLine($"[{DateTime.Now}] 余额不足，持有: {balances.GetValueOrDefault(baseCurrency.ToLower(), 0)} {baseCurrency}");
                        }

                        break; // 只处理第一个符合条件的买单
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{DateTime.Now}] 错误: {ex.Message}");
            }
        }
        static async Task<OrderBookResponse> GetOrderBook(string symbol)
        {
            string url = $"https://api.gateio.ws/api/v4/spot/order_book?currency_pair={symbol}&limit=10";
            
            var response = await client.GetAsync(url);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<OrderBookResponse>(content);
            }
            
            return null;
        }
        static async Task<Dictionary<string, decimal>> GetBalances()
        {
            var balances = new Dictionary<string, decimal>();
            string endpoint = "/api/v4/spot/accounts";
            
            var request = CreateSignedRequest(endpoint, HttpMethod.Get);
            var response = await client.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                var accounts = JsonConvert.DeserializeObject<List<AccountBalance>>(content);
                
                foreach (var account in accounts)
                {
                    if (decimal.Parse(account.available) > 0 || decimal.Parse(account.locked) > 0)
                    {
                        balances[account.currency.ToLower()] = 
                            decimal.Parse(account.available) + decimal.Parse(account.locked);
                    }
                }
            }
            
            return balances;
        }
        static async Task<bool> CreateSellOrder(string symbol, string amount, string price)
        {
            string endpoint = "/api/v4/spot/orders";
            
            var requestBody = new
            {
                currency_pair = symbol,
                type = "limit",
                side = "sell",
                amount = amount,
                price = price,
                time_in_force = "ioc" // 立即成交或取消
            };
            
            var jsonBody = JsonConvert.SerializeObject(requestBody);
            var request = CreateSignedRequest(endpoint, HttpMethod.Post, jsonBody);
            
            var response = await client.SendAsync(request);
            
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[{DateTime.Now}] 订单响应: {content}");
                return true;
            }
            else
            {
                string error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[{DateTime.Now}] 下单失败: {error}");
                return false;
            }
        }
        
        static HttpRequestMessage CreateSignedRequest(string endpoint, HttpMethod method, string body = null)
        {
            string timestamp = GetTimestamp();
            string signatureString = GetSignatureString(method, endpoint, body, timestamp);
            string sign = Sign(signatureString);
            
            var request = new HttpRequestMessage(method, $"https://api.gateio.ws{endpoint}");
            request.Headers.Add("KEY", _settings.ApiKey);
            request.Headers.Add("Timestamp", timestamp);
            request.Headers.Add("SIGN", sign);
            
            if (body != null)
            {
                request.Content = new StringContent(body, Encoding.UTF8, "application/json");
            }
            
            return request;
        }
        
        static string GetTimestamp()
        {
            return ((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds().ToString();
        }
        
        static string GetSignatureString(HttpMethod method, string endpoint, string body, string timestamp)
        {
            string bodyHash = "";
            if (!string.IsNullOrEmpty(body))
            {
                using (var sha512 = SHA512.Create())
                {
                    var hash = sha512.ComputeHash(Encoding.UTF8.GetBytes(body));
                    bodyHash = BitConverter.ToString(hash).Replace("-", "").ToLower();
                }
            }
            
            return $"{method.Method}\n{endpoint}\n\n{bodyHash}\n{timestamp}";
        }
        
        static string Sign(string signatureString)
        {
            using (var hmac = new HMACSHA512(Encoding.UTF8.GetBytes(_settings.ApiSecret)))
            {
                var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(signatureString));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
