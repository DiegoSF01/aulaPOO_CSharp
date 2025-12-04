//ex 1
Pessoa p = new Pessoa();
p.Nome = "Diego";
p.idade = 18;
p.n1 = 7.5;

p.CalcularMedia();
p.Apresentar();

string titularname;
int nuconta1;
Console.WriteLine("Bem-vindo ao banco!");

bool veriti = true;
do
{
    Console.Write("Qual seu nome titular: ");
    titularname = Console.ReadLine();

    if (titularname == "")
    {
        Console.WriteLine("Digite um nome válido! Tente novamente.");
        veriti = true;
    }
    else
    {
        veriti = false;
    }
} while (veriti);

bool verinc = true;
do
{
    Console.Write("Qual seu número da conta: ");
    string nuconta = Console.ReadLine();

    if (int.TryParse(nuconta, out nuconta1))
    {
        verinc = false;
    }
    else
    {
        Console.WriteLine("Digite um número válido! Tente novamente.");
        verinc = true;
    }
} while (verinc);

conta c1 = new conta(titularname, nuconta1);

bool sair = true;
do
{
    Console.WriteLine($"Conta: {c1.numeroConta} | Titular: {c1.Titular} | Saldo: {c1.saldo:C}");
    Console.WriteLine("Digite 0 para sair e qualquer outra tecla para continuar.");
    string sairv = Console.ReadLine();

    bool veridepsac;
    if(sairv == "0")
    {
        Console.WriteLine("Obrigado e volte sempre!");
        veridepsac = false;
        sair = false;
    }
    else
    {
        veridepsac = true;
        sair = true;
    }

    while (veridepsac)
    {
        Console.Write("Deposito = D || Sacar = S: ");
        string depsac = Console.ReadLine().ToUpper();

        if (depsac == "D")
        {
            c1.Depositar();
            Console.WriteLine("Deposito realizado!");
            veridepsac = false;
        }
        else if (depsac == "S")
        {
            c1.Sacar();
            veridepsac = false;
            Console.WriteLine("Saqui realizado!");
        }
        else
        {
            veridepsac = false;
        }
    }
} while (sair);

public class Pessoa
{
    public string Nome { get; set; }
    public int idade { get; set; }
    public double n1 { get; set; }
    public double n2 { get; private set; }
    public double media { get; set; }

    public Pessoa()
    {
        n2 = 8.0;
    }

    public void CalcularMedia()
    {
       media = (n1 + n2) / 2;
    }

    public void Apresentar()
    {
        Console.WriteLine($"Olá, {Nome}, você tem {idade} anos e possui {media} de média");
    }
}

//ex 2

public class conta
{
    public string Titular { get; set; }
    public double saldo { get; private set; } = 0;
    public int numeroConta { get; set; }

    public conta(string titular, int numeroconta)
    {

    }

    public void Depositar()
    {
        bool veridep;
        do
        {
            Console.Write("Quanto será o deposito a ser realizado: R$");
            string depvalor = Console.ReadLine();

            if(double.TryParse(depvalor, out double depvalor1))
            {
                saldo = saldo + depvalor1;
                veridep = false;
            }
            else
            {
                Console.WriteLine("Digite um valor válido! Tente novamente.");
                veridep = true;
            }
        } while (veridep);
    }

    public void Sacar()
    {
        bool verisac;
        do
        {
            Console.Write("Quanto será o saqui a ser realizado: R$");
            string sacvalor = Console.ReadLine();

            if (double.TryParse(sacvalor, out double sacvalor1))
            {
                if(saldo < sacvalor1)
                {
                    Console.WriteLine("Saldo insuficiente!");
                    verisac = true;
                }
                else
                {
                    saldo = saldo - sacvalor1;
                    verisac = false;
                }
            }
            else
            {
                Console.WriteLine("Digite um valor válido! Tente novamente.");
                verisac = true;
            }
        } while (verisac);
    }
}