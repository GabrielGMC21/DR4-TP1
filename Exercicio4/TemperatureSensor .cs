using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio4
{
    internal class TemperatureSensor
    {
        public event EventHandler TemperatureExceeded;

        public void lerTemperatura(double temperatura)
        {
            if (temperatura > 100)
            {
                OnTemperatureExceeded();
            } else Console.WriteLine("A temperatura está abaixo do limite");
        }

        protected virtual void OnTemperatureExceeded()
        {
            TemperatureExceeded?.Invoke(this, EventArgs.Empty);
        }

    }
}
