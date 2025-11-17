using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Delegate {
    // 自定义委托
    // 定义一个委托，接受一个订单ID和新的订单状态作为参数
    public delegate void OrderStatusChangedDelegate(int orderId, string newStatus);
    internal class delegate2 {
        
        // 订单类
        public class Order {
            public int OrderId { get; set; }
            public string Status { get; set;}

            // 状态变更事件
            public event OrderStatusChangedDelegate OnOrderStatusChanged;

            public void UpdateStatus(string newStatus) {
                Status = newStatus;
                // 触发订单状态改变事件
                OnOrderStatusChanged?.Invoke(OrderId, Status);
            }
        }

        // 监听器，监听订单状态变化
        public static void OnOrderStatusChange(int orderId, string newStatus) {
            Console.WriteLine($"订单 {orderId} 的状态变更为: {newStatus}");
        }

        // 新的服务模块：客户通知服务
        public static void NotifyCustomer(int orderId, string newStatus) {
            Console.WriteLine($"正在向客户发送订单 {orderId} 状态更新的通知: {newStatus}");
        }

        static void Main(string[] args) {
            var order = new Order { OrderId = 101, Status = "已下单" };

            // 将OnOrderStatusChange方法注册为订单状态变化的监听器
            order.OnOrderStatusChanged += OnOrderStatusChange;

            // 添加新的服务模块：将NotifyCustomer方法注册为监听器
            order.OnOrderStatusChanged += NotifyCustomer;

            // 更新订单状态
            order.UpdateStatus("已发货");

            // 再次更新订单状态
            order.UpdateStatus("已完成");
        }

    }
}
