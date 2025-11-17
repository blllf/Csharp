using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.Delegate {
   
    internal class Event1 {
        static void Main(string[] args) {
            Button button = new Button();
            button.Click += Button_Click;
            button.OnClick();
        }

        private static void Button_Click(object sender, EventArgs e) {
            Console.WriteLine("Button clicked!");
        }
    }

    class Button { 
        //定义一个事件
        public event EventHandler Click;

        // 引发事件的方法
        public void OnClick() {
            if (Click != null) {
                Click(this, EventArgs.Empty);
            }
        }
    }
}
