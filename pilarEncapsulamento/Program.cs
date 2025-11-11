public class ContaBancaria {
    // Propriedade que só existe no seu contexto de criação - Classe conta bancária
    private decimal saldo;

    // Protected é uma propriedade que pode ser acessada fora do contexto de criação mas que tenha uma relação direta - classes filhas
    protected decimal poupanca;

    public void Depositar(decimal dinheiro){
        saldo += dinheiro;
    }

    public void Saque(decimal dinheiro){
        saldo += dinheiro;
    }

    public void ConsultarSaldo() {
        Console.WriteLine(saldo);
    }
}

public class ContaDigital : ContaBancaria {
    public void GuardarDinheiroPoupanca(decimal dinheiro) {
        poupanca += dinheiro;
    }
}

class Program {
    static void Main() {
        ContaBancaria conta = new ContaBancaria();

    }
}