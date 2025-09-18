using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula10
{
    internal class Empresa
    {
        public string Nome;
        public string End;
        public string Cidade;
        public string Estado;
        public double Valor;
        public int QtdFunc;


        public Empresa()
        {

        }

        public Empresa (string nome, string end, string cidade, string estado, double valor, int qtdFunc)
        {
                this.Nome = nome;
                this.End = end;
                this.Cidade = cidade;
                this.Estado = estado;
                this.Valor = valor;
                this.QtdFunc = qtdFunc;
        }

        public string imprimir()
        {
           return $"Nome : {Nome} \n Endereço: {End} \n Cidade: {Cidade} \n Estado: {Estado} \n Quantidade de Funcionários: {QtdFunc}\n";
        }
    }
}
