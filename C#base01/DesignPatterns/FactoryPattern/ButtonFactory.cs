using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.DesignPatterns.FactoryPattern {
    // 抽象工厂
    public abstract class ButtonFactory {
        // 抽象方法必须在派生类中重写
        public abstract IButton CreateButton();

        public void RenderDialog() {
            IButton button = CreateButton();
            button.Render();
        }

    }
}
