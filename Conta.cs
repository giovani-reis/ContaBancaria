using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DecimoProj
{
    internal class Conta
    {
        static double taxa = 5;

        //Atributos
        private int _numeroConta;
        public double Saldo { get; private set; }
        public string NomeTitular;

        //Contrutores
        public Conta() { 
            Saldo = 0;
            _numeroConta = 0;
        }

        //Propieties
        public int NumeroConta
        {
            get { return _numeroConta; }
            set
            {
                if (_numeroConta == 0)
                {
                    _numeroConta = value;
                }
            }
        }

        //Métodos
        public void AdicionaSaldo(double saldo)
        {
            Saldo += saldo;
        }

        public void EfetuaDeposito(double valor)
        {
            Saldo += valor;
        }

        public void EfetuaSaque(double valor)
        {
            Saldo -= (valor+taxa);
        }

        public override string ToString()
        {
            return "Conta " + _numeroConta
                + ", Titular: " + NomeTitular + ", Saldo: " + Saldo.ToString("n2", CultureInfo.InvariantCulture); 
        }



    }
}
