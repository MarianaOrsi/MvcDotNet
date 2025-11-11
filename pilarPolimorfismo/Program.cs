public class Animal {
    public virtual void EmitirSom() {
        Console.WriteLine("Som genérico");
    }

    /* SOBRECARGA */
    public virtual void EmitirSom(string fala) {
        Console.WriteLine(fala); 
    }
}


// Pegando a função EmitirSom da classe animal e mudando o seu comportamento
public class Cachorro : Animal {
    public override void EmitirSom() {
        Console.WriteLine("Au Au");
    }
}

public class Gato : Animal {
    public override void EmitirSom() {
        Console.WriteLine("Miauuuu");
    }
}


class Program {
    static void Main() {
        Animal animal = new Animal();
        animal.EmitirSom();

        Cachorro cachorro = new Cachorro();
        cachorro.EmitirSom();

        Gato gato = new Gato();
        gato.EmitirSom();
    }
}
