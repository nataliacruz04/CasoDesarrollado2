using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pjControlFacturas
{
    public class Factura
    {

        //Declaración de atributos privados
        private int txtNumFact;
        private DateTime txtFechaFact;
        private double txtMontoFact;

        static private double acumulado;
        static private int n;


        //Metodo constructor con parametros
        public Factura(int numFactura, DateTime fechaFact, double montoFact)
        {
            this.txtNumFact = numFactura;
            this.txtFechaFact = fechaFact;
            this.txtMontoFact = montoFact;
            acumulado += montoFact;
            n++;
        }
        //Metodos GET"s
        public int numFactura
        {
            get { return txtNumFact; }
        }
        public DateTime fechaFact
        {
            get { return txtFechaFact; }
        }
        public double montoFact
        {
            get { return txtMontoFact; }
        }
                
            public int totalFacturas()
            {
            return n;
            }

        public double calculaTotalSubtotal()
        {
            return acumulado;
        }

        public double calculaComision()
        {
            return 0.12 * calculaTotalSubtotal();
        }


    }

}


    


        
