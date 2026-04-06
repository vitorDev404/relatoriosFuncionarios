#  Relatório de Funcionários em C#

Projeto desenvolvido com foco em **automação de processamento de dados**, utilizando C#.

Este projeto simula um cenário real de empresa, onde é necessário ler dados de um arquivo, processá-los e gerar relatórios automaticamente.

---

## Funcionalidades

-  Leitura de arquivo CSV
-  Conversão de dados em objetos (Programação Orientada a Objetos)
-  Processamento de dados com LINQ
-  Geração automática de relatório em arquivo `.txt`
-  Agrupamento de funcionários por departamento

---

##  Conceitos aplicados

- C#
- Programação Orientada a Objetos (OOP)
- LINQ
- Manipulação de arquivos (File.ReadAllLines / File.WriteAllLines)
- Estrutura de dados (List)
- ETL (Extract, Transform, Load)

---

##  Estrutura do projeto
RelatorioFuncionarios/
│
├── Program.cs
├── funcionarios.csv
└── relatorio.txt
## Exemplo de entrada (CSV)
Nome,Salario,Departamento
Joao,3000,TI
Maria,4500,RH
Pedro,2000,TI
Ana,5000,Financeiro
##  Exemplo de saída

Total de funcionários: 4
Salário médio: 3625.00
Funcionários por departamento:
TI: 2 funcionários
RH: 1 funcionários
Financeiro: 1 funcionários

##  Como executar

1. Clone o repositório:
git clone https://github.com/seu-usuario/RelatorioFuncionarios.git
2. Acesse a pasta:
cd RelatorioFuncionarios
3. Execute o projeto:
dotnet run
---
##  Melhorias futuras

- [ ] Tratamento de erros no CSV
- [ ] Interface gráfica
- [ ] Transformar em API (ASP.NET Core)
- [ ] Integração com banco de dados

---

##  Contexto

Projeto desenvolvido como parte do aprendizado em backend com C#, com foco em automação de processos e manipulação de dados — habilidades utilizadas em ambientes corporativos.

---

##  Autor

Desenvolvido por Vitor

 LinkedIn: https://www.linkedin.com/in/seu-link/](https://www.linkedin.com/in/devvitorfernandes/
