class Program {
    static void Main(string[] args)
    {
        string[] linhas = File.ReadAllLines(@"C:\Users\vitor\Desktop\funcionarios.csv");
        List<Funcionario> funcionarios = new List<Funcionario>();
            for (int i = 1; i < linhas.Length; i++)
            {
                var dados = linhas[i].Split(',');
                Funcionario f = new Funcionario
                {
                    Nome = dados[0],
                    Salario = double.Parse(dados[1]),
                    Departamento = dados[2]
                };
                funcionarios.Add(f);
                int total = funcionarios.Count;
                double media = funcionarios.Average(f => f.Salario);
                var porDepartamento = funcionarios.GroupBy(f => f.Departamento).Select(g => new {
                    Departamento = g.Key,
                    Quantidade = g.Count()
                });
                List<string> relatorio = new List<string>();
                relatorio.Add($"Total de funcionários: {total}");
                relatorio.Add($"Salário médio: {media}");
                relatorio.Add("");
                relatorio.Add("Funcionários por departamento:");
                foreach(var item in porDepartamento)
                {
                    relatorio.Add($"{item.Departamento}: {item.Quantidade} funcionarios");
                }
                File.WriteAllLines(@"C:\Users\vitor\Desktop\relatorio.txt", relatorio);
            }
        Console.WriteLine("Relatório gerado");
    }
    }
class Funcionario
{
    public string Nome { get; set; }
    public double Salario { get; set; }
    public string Departamento { get; set; }
}
