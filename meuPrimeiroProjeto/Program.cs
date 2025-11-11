// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// TipoDeDado nomeVariavel = valorVariavel
string nome = "Mariana";
// string, int, double, char, float, bool, date, datetime

int numeroInteiro = 1;

double preco = 5.60;

float altura = 1.80f;

bool boleanos = true;

char caracter = 'A';

////////////////////////////////////////////////////////////////////////////////////
/// COMPARADORES
////////////////////////////////////////////////////////////////////////////////////

// Comparar se há igualdade entre 2 valores:
Console.WriteLine(5 == 5);

// Comparar se há diferença entre 2 valores:
Console.WriteLine( 5 != 5);

// Compara se um valor é maior que outro
Console.WriteLine( 5 > 5);

// Compara se um valor é menor que outro
Console.WriteLine( 4 < 5);

// Compara se um valor é maior ou igual que outro
Console.WriteLine( 5 >= 5);

// Compara se um valor é menor ou igual que outro
Console.WriteLine( 5 <= 5);

////////////////////////////////////////////////////////////////////////////////////
/// COMPARADORES LÓGICOS
////////////////////////////////////////////////////////////////////////////////////

// && (E)
// || (OU)
// ! (não / oposto)

Console.WriteLine(5 == 5 && 8 == 8); //true

Console.WriteLine(5 == 5 && 18 == 8); //false


Console.WriteLine(2 == 2 || 2 == 2); //true

Console.WriteLine(2 == 4 || 2 == 2); //true


Console.WriteLine(!true == false); // Verificando se true é diferente de false

Console.WriteLine(!(2 == 4 || 2 == 2));


////////////////////////////////////////////////////////////////////////////////////

bool noite = true;

if(noite){
    Console.WriteLine("Agora é noite");
} else{
    Console.WriteLine("Agora é dia");
}


var idade = 20;

if(idade < 18 ){
    Console.WriteLine("A pessoa é menor de idade");
} else if(idade >= 18 && idade < 21){
    Console.WriteLine("Pessoa maior de idade mas não maior idade legal");
}else{
    Console.WriteLine("Maior de idade legal");
}


/// if ternário

var condicao = (noite) ? "Agora é noite" : "Agora é dia";


int diaSemana = 6;
switch(diaSemana)
{
    case 1:
        Console.WriteLine("Domingo");
        break;
    case 2:
        Console.WriteLine("Segunda-feira");
        break;
    case 3:
        Console.WriteLine("Terça-feira");
        break;
    case 4:
        Console.WriteLine("Quarta-feira");
        break;
    case 5:
        Console.WriteLine("Quinta-feira");
        break;
    case 6:
        Console.WriteLine("Sexta-feira");
        break;
    case 7:
        Console.WriteLine("Sabado-feira");
        break;
    default:
        Console.WriteLine("Dia da semana invalido");
        break;
}

////////////////////////////////////////////////////////////////////////////////////
/// LAÇOS DE REPETIÇÃO
////////////////////////////////////////////////////////////////////////////////////

// - ENQUANTO (WHILE)

int numero = 1;

while(numero < 10){
    Console.WriteLine(numero);
    numero++;
}


int numero2 = 1;

do
{
    Console.WriteLine(numero2);
    numero2++;

} while (numero2 < 10);

// for: valor inicial; condição; processamento
for(int valor = 0; valor < 10; valor++){
    Console.WriteLine(valor);
}

////////////////////////////////////////////////////////////////////////////////////
/// FUNÇÕES
////////////////////////////////////////////////////////////////////////////////////

static string informarNome(string nome){
    return nome;
}
Console.WriteLine(informarNome("Mariana Orsi"));


// Função que não devolve o valor, só processa
void somarValores(int numero1, int numero2)
{
    Console.WriteLine(numero1 + numero2);
}

somarValores(10, 20);


////////////////////////////////////////////////////////////////////////////////////
/// VETORES E MATRIZES
////////////////////////////////////////////////////////////////////////////////////

// O array sempre começa no número 0
int[] arrayNumeros = new int[3];


int[] array = { 10, 20, 30, 40, 50 }; // armazenando vários números inteiros
int valorr = array[1]; // acessa o segundo elemento, visto que o array sempre conta a partir do número 0 (0..1..2..3..)
Console.WriteLine(valorr); // retorna o número 20 que está na posição 1 do vetor


////////////////////////////////////////////////////////////////////////////////////

int[,] matrizNumeros = new int[3, 3];

matrizNumeros[0, 0] = 1;
matrizNumeros[0, 1] = 2;
matrizNumeros[0, 2] = 3;

matrizNumeros[1, 0] = 4;
matrizNumeros[2, 1] = 5;
matrizNumeros[3, 2] = 6;

matrizNumeros[2, 2] = 7;
matrizNumeros[2, 1] = 8;
matrizNumeros[2, 2] = 9;










