using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Neuron
    {
        public int ID
        {
            get;
            set; 
        }
        public string Nazwa
        {
            get;
            set;
        } = "";
        public string NeuronType
        {
            get;
            set;
        } = "";
        public string BrainRegion
        {
            get;
            set;
        } = "";
        public string opis
        {
            get;
            set;
        } = ""; 
    }
}
