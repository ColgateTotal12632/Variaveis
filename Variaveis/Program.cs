// Atalho de comentario: ctrl + k + c


// String para armazenar texto
string nome = "Matheus";


// Int para armazenar numeros inteiros
int idade = 16;


// Tipo de variável para valores decimais: 1.5, 2.5, 3.5
float altura = 1.75f; // Sufixo 'f' para indicar que é um float
double preco = 17.5; // Double é mais preciso que float
decimal saldo = 1000.50m; // Sufixo 'm' para indicar que é um decimal


// Tipo de variável para valores lógicos: true ou false
bool estudante = true; // ou false


// Tipo de variável para valores únicos: 'A', 'B' e etc
char genero = 'M'; // ou 'F'


// Tipo de variável para valores constantes: PI = 3.14
const double pi = 3.14; // Constante, não pode ser alterada


// Exibindo as variáveis no console
// Forma 1
Console.WriteLine("Nome: " + nome);
// Forma 2 - Interpolação de strings
Console.WriteLine($"O {nome} tem {idade} anos.");
// Forma 3 - Concatenação de strings
Console.WriteLine("O " + nome + " tem " + idade + " anos");


// Utilizando \n para pular linha
// Semelhante ao <br> do HTML que já utilizamos
Console.WriteLine($"\n O valor de pi é: {pi}.");