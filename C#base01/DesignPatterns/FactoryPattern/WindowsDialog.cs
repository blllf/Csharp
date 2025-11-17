using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.DesignPatterns.FactoryPattern {

    // 具体工厂类
    public class WindowsDialog : ButtonFactory {
        public override IButton CreateButton() {
            return new WindowsButton();
        }
    }
}
