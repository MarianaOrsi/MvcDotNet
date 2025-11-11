public abstract class FormaGeometrica {
    public decimal Area;


    public class Quadrado : FormaGeometrica {

    public Quadrado(decimal ValorLargura, decimal ValorAltura) {}
        largura = ValorLargura;
        altura = ValorAltura;    
    }

    public decimal largura;
    public decimal altura;
    
}

class Program {
    static void Main() {

        // Uma classe abstrata nunca gera um objeto!
        // FormaGeometrica forma = new FormaGeometrica();

        Quadrado quadrado = new Quadrado(15, 15);
        // quadrado.largura = 12;
        // quadrado.altura = 12;
        quadrado.Area = quadrado.largura * quadrado.altura;
    }
}