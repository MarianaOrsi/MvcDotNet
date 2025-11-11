public class Veiculo {

    public string Marca;
    public void LigarMotor() {

        Console.WriteLine("Veiculo ligado!");
    }
}

public class Carro : Veiculo {
    public int quantidadePoras;
}

public class Moto : Veiculo {
    public int cilindradas;
}

class Program {
    static void Main() {
        Carro meuCarro = new Carro(); // Criando uma instância da classe Carro

        meuCarro.quantidadePoras = 2;
        meuCarro.Marca = "Honda Civic";
        meuCarro.LigarMotor();

        Moto minhaMoto = new Moto();

        minhaMoto.cilindradas = 150;
        minhaMoto.Marca = "Harley";
        minhaMoto.LigarMotor();
    }
}

