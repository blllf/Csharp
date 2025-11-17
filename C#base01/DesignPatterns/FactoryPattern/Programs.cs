using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_base01.DesignPatterns.FactoryPattern {
    public class Programs {
        static void Main(string[] args) {
            ButtonFactory bf;
            var os = Environment.OSVersion.Platform.ToString();
            if (os.Contains("Win")) {
                bf = new WindowsDialog();
            }
            else {
                bf = new MacDialog();
            }
            bf.RenderDialog();
        }
    }
}
