using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.DesignPatterns.FactoryPattern {
    public class WindowsButton : IButton {
        public void Render() {
            Console.WriteLine("渲染 Windows 按钮");
        }
    }
}
